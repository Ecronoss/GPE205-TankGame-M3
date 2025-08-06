using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TankPawn : Pawn

{
    public MeshRenderer shield;
    private MeshRenderer shieldMesh;
    private MeshRenderer starMesh;
    private Collider starDmg;
    public void Awake()
    {

    }

    // Start called before first frame update
    protected override void Start()
    {
        //Add tank pawn to GM list
        GameManager.gameInstance.pawns.Add(this);
        gameObject.name = "Tank " + GameManager.gameInstance.pawns.Count;

        shieldMesh = transform.Find("Shield").GetComponent<MeshRenderer>();
        if (shieldMesh != null)
        {
            shieldMesh.enabled = false;
        }


        starMesh = transform.Find("MorningStar").GetComponent<MeshRenderer>();
        MeshRenderer[] starMeshChild = transform.Find("MorningStar").GetComponentsInChildren<MeshRenderer>();
        if (starMesh != null)
        {
            starMesh.enabled = false;
            foreach (MeshRenderer renderer in starMeshChild)
            {
                renderer.enabled = false;
            }
        }


        mover = GetComponent<TankMover>();
        shooter = GetComponent<TankShooter>();
        health = GetComponent<Health>();

    }

    // Update is called once per frame
    protected override void Update()
    {
        ShieldCheck();
        starCheck();
    }

    public void OnDestroy()
    {
        // Remove tank from GM list
        GameManager.gameInstance.pawns.Remove(this);
    }

    private TankMover mover;

    //Forward Backward movement
    public override void MoveForward()
    {
        mover.MoveForward(moveSpeed);
    }

    public override void MoveBackward()
    {
        mover.MoveBackward(moveSpeed);
    }

    //Rotation
    public override void RotateRight()
    {
        mover.RotateRight(rotateSpeed);
    }

    public override void RotateLeft()
    {
        mover.RotateLeft(rotateSpeed);
    }

    //Jumping
    public override void Jump()
    {
        mover.Jump();
    }

    //Shoot
    public override void Shoot()
    {
        shooter.TryShoot(this);
    }

    //Big bullet shot
    public override void ShotGun()
    {
        shooter.TryShotGun(this);
    }

    //Mine Drop
    public override void DropMine()
    {
        shooter.TryDropMine(this);
    }

    public override void RotateToward(Vector3 targetPosition)
    {
        //Find target vector
        Vector3 vectorToTarget = targetPosition - this.transform.position;
        vectorToTarget.y = 0f;
        //Find rotation to aim at vector
        Quaternion rotationVector = Quaternion.LookRotation(vectorToTarget, Vector3.up);
        //Change rotation based on turn speed
        this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, rotationVector, this.rotateSpeed * Time.deltaTime);
    }

    public override void Seek(Vector3 position)
    {
        //Rotate toward target
        RotateToward(position);
        //Movement
        MoveForward();
    }

    //Overrides that refer back to the Seek function
    public override void Seek(GameObject objectTarget)
    {
        Seek(objectTarget.transform.position);
    }

    public override void Seek(Controller controllerTarget)
    {
        Seek(controllerTarget.pawn.gameObject);
    }

    public override void ShieldCheck()
    {
        if (shieldActive == true)
        {
            if (shieldMesh != null)
            {
                shieldMesh.enabled = true;
            }
        }
        else
        {
            if (shieldMesh != null)
            {
                shieldMesh.enabled = false;
            }
        }
    }

    public override void starCheck()
    {
        if (starActive == true)
        {
            starOn();
        }
        if (starActive == false)
        {
            starOff();
        }
    }
    
    public virtual void starOn()
	{
		starActive = true;
		starMesh = transform.Find("MorningStar").GetComponent<MeshRenderer>();
        starDmg = transform.Find("MorningStar").GetComponent<Collider>();
        MeshRenderer[] starMeshChild = transform.Find("MorningStar").GetComponentsInChildren<MeshRenderer>();
        if (starMesh != null)
        {
            starMesh.enabled = true;
            foreach (MeshRenderer renderer in starMeshChild)
            {
                renderer.enabled = true;
                starDmg.enabled = true;
            }
        }
	}
	public virtual void starOff()
	{
		starActive = false;
		starMesh = transform.Find("MorningStar").GetComponent<MeshRenderer>();
        starDmg = transform.Find("MorningStar").GetComponent<Collider>();
		MeshRenderer[] starMeshChild = transform.Find("MorningStar").GetComponentsInChildren<MeshRenderer>();
		if (starMesh != null)
		{
			starMesh.enabled = false;
            foreach (MeshRenderer renderer in starMeshChild)
            {
                renderer.enabled = false;
                starDmg.enabled = false;
			}
		}
	}


}

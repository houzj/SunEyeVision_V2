
void FUN_180169910(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined1 local_res8;
  
  uVar1 = (**(code **)(*param_1 + 0x88))(param_1,param_3);
  (**(code **)(*param_1 + 0x90))(param_1,param_3,uVar1);
  FUN_180168210(param_2,uVar1,local_res8);
  return;
}


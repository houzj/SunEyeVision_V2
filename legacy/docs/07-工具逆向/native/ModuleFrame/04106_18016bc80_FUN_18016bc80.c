
void FUN_18016bc80(longlong *param_1,longlong param_2,int param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = (**(code **)(*param_1 + 0x88))(param_1,param_4,param_3,param_4,0);
  *(undefined8 *)(*(longlong *)(param_2 + 8) + 8 + (longlong)param_3 * 8) = uVar1;
  return;
}


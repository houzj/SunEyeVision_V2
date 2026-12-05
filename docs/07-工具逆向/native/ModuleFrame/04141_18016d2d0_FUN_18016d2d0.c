
void FUN_18016d2d0(undefined8 param_1,longlong param_2,int param_3,int param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar2 = *(longlong *)(param_2 + 0x10);
  lVar1 = lVar2 + (longlong)param_4 * 8;
  uVar3 = *(undefined8 *)(lVar2 + 8 + (longlong)param_3 * 8);
  *(undefined8 *)(lVar2 + (longlong)param_3 * 8 + 8) = *(undefined8 *)(lVar1 + 8);
  *(undefined8 *)(lVar1 + 8) = uVar3;
  return;
}


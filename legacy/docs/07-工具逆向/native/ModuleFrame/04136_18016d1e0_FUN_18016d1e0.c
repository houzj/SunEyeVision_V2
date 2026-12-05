
void FUN_18016d1e0(undefined8 param_1,longlong param_2,int param_3,int param_4)

{
  longlong lVar1;
  undefined4 uVar2;
  longlong lVar3;
  
  lVar3 = *(longlong *)(param_2 + 8);
  lVar1 = lVar3 + (longlong)param_4 * 4;
  uVar2 = *(undefined4 *)(lVar3 + 8 + (longlong)param_3 * 4);
  *(undefined4 *)(lVar3 + (longlong)param_3 * 4 + 8) = *(undefined4 *)(lVar1 + 8);
  *(undefined4 *)(lVar1 + 8) = uVar2;
  return;
}


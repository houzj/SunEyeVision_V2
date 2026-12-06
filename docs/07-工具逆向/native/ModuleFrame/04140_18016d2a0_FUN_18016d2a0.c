
void FUN_18016d2a0(undefined8 param_1,longlong param_2,int param_3,int param_4)

{
  undefined1 uVar1;
  longlong lVar2;
  longlong lVar3;
  
  lVar3 = (longlong)param_4 + *(longlong *)(param_2 + 8);
  lVar2 = *(longlong *)(param_2 + 8) + (longlong)param_3;
  uVar1 = *(undefined1 *)(lVar2 + 8);
  *(undefined1 *)(lVar2 + 8) = *(undefined1 *)(lVar3 + 8);
  *(undefined1 *)(lVar3 + 8) = uVar1;
  return;
}


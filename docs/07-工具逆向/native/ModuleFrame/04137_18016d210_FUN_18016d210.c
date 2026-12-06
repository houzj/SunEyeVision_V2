
void FUN_18016d210(undefined8 param_1,longlong param_2,int param_3,int param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  
  lVar2 = *(longlong *)(param_2 + 8);
  uVar1 = *(undefined4 *)(lVar2 + 8 + (longlong)param_3 * 4);
  *(undefined4 *)(lVar2 + 8 + (longlong)param_3 * 4) =
       *(undefined4 *)(lVar2 + 8 + (longlong)param_4 * 4);
  *(undefined4 *)(lVar2 + 8 + (longlong)param_4 * 4) = uVar1;
  return;
}


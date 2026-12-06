
void FUN_1806bf0d0(undefined8 param_1,undefined8 param_2,int param_3,int param_4)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = FUN_1806fcda0(param_2);
  lVar2 = *(longlong *)(lVar2 + 0x10);
  uVar1 = *(undefined8 *)(lVar2 + 8 + (longlong)param_3 * 8);
  *(undefined8 *)(lVar2 + (longlong)param_3 * 8 + 8) =
       *(undefined8 *)(lVar2 + 8 + (longlong)param_4 * 8);
  *(undefined8 *)(lVar2 + (longlong)param_4 * 8 + 8) = uVar1;
  return;
}



undefined8 FUN_18063b140(longlong *param_1,ulonglong param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined1 *puVar3;
  
  lVar2 = *param_1;
  if (*(longlong *)(lVar2 + 0x20) - *(longlong *)(lVar2 + 0x18) < 0x15) {
    FUN_1805fbdb0(lVar2,0x15);
  }
  puVar1 = *(undefined1 **)(lVar2 + 0x18);
  *(undefined1 **)(lVar2 + 0x18) = puVar1 + 0x15;
  puVar3 = puVar1;
  if ((longlong)param_2 < 0) {
    *puVar1 = 0x2d;
    puVar3 = puVar1 + 1;
    param_2 = ~param_2 + 1;
  }
  lVar2 = FUN_18063a230(param_2,puVar3);
  lVar2 = (lVar2 - (longlong)puVar1) + -0x15;
  *(longlong *)(*param_1 + 0x18) = *(longlong *)(*param_1 + 0x18) + lVar2;
  return CONCAT71((int7)((ulonglong)lVar2 >> 8),1);
}


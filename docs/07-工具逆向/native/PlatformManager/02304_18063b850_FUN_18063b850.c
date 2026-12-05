
undefined8 FUN_18063b850(longlong *param_1)

{
  undefined1 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined1 *puVar4;
  
  FUN_18063baa0();
  if (param_1[5] - param_1[4] < 0x10) {
    FUN_1805fdf10(param_1 + 1);
  }
  puVar2 = (undefined8 *)param_1[4];
  param_1[4] = (longlong)(puVar2 + 2);
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = 0;
    *(undefined1 *)(puVar2 + 1) = 1;
  }
  lVar3 = *param_1;
  if (*(longlong *)(lVar3 + 0x20) - *(longlong *)(lVar3 + 0x18) < 1) {
    FUN_1805fbdb0(lVar3,1);
  }
  puVar4 = *(undefined1 **)(lVar3 + 0x18);
  puVar1 = puVar4 + 1;
  *(undefined1 **)(lVar3 + 0x18) = puVar1;
  *puVar4 = 0x5b;
  return CONCAT71((int7)((ulonglong)puVar1 >> 8),1);
}


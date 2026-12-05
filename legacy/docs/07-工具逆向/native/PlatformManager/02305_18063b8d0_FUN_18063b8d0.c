
undefined8 FUN_18063b8d0(longlong *param_1)

{
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 *puVar3;
  
  lVar1 = *param_1;
  if (*(longlong *)(lVar1 + 0x20) - *(longlong *)(lVar1 + 0x18) < 4) {
    FUN_1805fbdb0(lVar1,4);
  }
  puVar2 = *(undefined1 **)(*param_1 + 0x18);
  *(undefined1 **)(*param_1 + 0x18) = puVar2 + 1;
  *puVar2 = 0x6e;
  puVar2 = *(undefined1 **)(*param_1 + 0x18);
  *(undefined1 **)(*param_1 + 0x18) = puVar2 + 1;
  *puVar2 = 0x75;
  puVar2 = *(undefined1 **)(*param_1 + 0x18);
  *(undefined1 **)(*param_1 + 0x18) = puVar2 + 1;
  *puVar2 = 0x6c;
  puVar3 = *(undefined1 **)(*param_1 + 0x18);
  puVar2 = puVar3 + 1;
  *(undefined1 **)(*param_1 + 0x18) = puVar2;
  *puVar3 = 0x6c;
  return CONCAT71((int7)((ulonglong)puVar2 >> 8),1);
}


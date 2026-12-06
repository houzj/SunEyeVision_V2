
undefined8 FUN_180655b90(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puStack_30;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  puStack_30 = (undefined8 *)0x0;
  puStack_28 = (undefined8 *)0x0;
  uStack_20 = 0;
  FUN_18058cf50(param_2,&UNK_1807cd240,&puStack_30);
  puVar2 = puStack_28;
  puVar1 = puStack_30;
  if ((ulonglong)((longlong)puStack_28 - (longlong)puStack_30 >> 5) < 8) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807d8318,&UNK_1807e4ec8,0x274);
    }
  }
  else {
    puVar8 = puStack_30 + 0x10;
    if (0xf < (ulonglong)puStack_30[0x13]) {
      puVar8 = (undefined8 *)*puVar8;
    }
    iVar4 = atoi(puVar8);
    if (iVar4 != 1) {
      puVar8 = puVar1 + 8;
      if (0xf < (ulonglong)puVar1[0xb]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      iVar4 = atoi(puVar8);
      puVar8 = puVar1 + 0x1c;
      if (0xf < (ulonglong)puVar1[0x1f]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      iVar5 = atoi(puVar8);
      puVar8 = puVar1 + 0x14;
      if (0xf < (ulonglong)puVar1[0x17]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      iVar6 = atoi(puVar8);
      for (puVar8 = *(undefined8 **)*param_3; puVar8 != (undefined8 *)*param_3;
          puVar8 = (undefined8 *)*puVar8) {
        if ((*(int *)(puVar8 + 2) == iVar4) || ((iVar5 == 0 && (*(int *)(puVar8 + 2) == iVar6)))) {
          uVar7 = 1;
          goto code_r0x000180655cb8;
        }
      }
    }
  }
  uVar7 = 0;
code_r0x000180655cb8:
  puVar8 = puVar1;
  if (puVar1 != (undefined8 *)0x0) {
    for (; puVar8 != puVar2; puVar8 = puVar8 + 4) {
      if (0xf < (ulonglong)puVar8[3]) {
        __3_YAXPEAX_Z(*puVar8);
      }
      puVar8[3] = 0xf;
      puVar8[2] = 0;
      *(undefined1 *)puVar8 = 0;
    }
    __3_YAXPEAX_Z(puVar1);
  }
  return uVar7;
}


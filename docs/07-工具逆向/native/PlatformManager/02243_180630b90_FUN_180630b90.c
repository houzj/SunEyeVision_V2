
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180630b90(undefined8 param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined1 auStack_168 [32];
  undefined4 uStack_148;
  undefined8 *puStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  char acStack_118 [256];
  ulonglong uStack_18;
  longlong lVar5;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  uStack_130 = 0;
  puStack_138 = (undefined8 *)FUN_1806395c0(param_1,0,0);
  FUN_18061d490(param_1,&puStack_138);
  FUN_180577de0(param_2,&UNK_1807d7da4,3);
  acStack_118[0] = '\0';
  func_0x000180746610(acStack_118 + 1,0,0xff);
  puVar3 = puStack_138;
  for (puVar1 = (undefined8 *)*puStack_138; puVar1 != puVar3; puVar1 = (undefined8 *)*puVar1) {
    if (puVar1 != (undefined8 *)*puVar3) {
      FUN_180581e20(param_2,&UNK_1807cc60c,1);
    }
    uStack_148 = *(undefined4 *)((longlong)puVar1 + 0x14);
    _snprintf(acStack_118,0xff,&UNK_1807e2bb8,(longlong)puVar1 + 0x5c);
    if (acStack_118[0] == '\0') {
      lVar4 = 0;
    }
    else {
      lVar5 = -1;
      do {
        lVar4 = lVar5 + 1;
        lVar2 = lVar5 + 1;
        lVar5 = lVar4;
      } while (acStack_118[lVar2] != '\0');
    }
    FUN_180581e20(param_2,acStack_118,lVar4);
  }
  puVar1 = (undefined8 *)*puVar3;
  *puVar3 = puVar3;
  puVar3[1] = puVar3;
  while (puVar1 != puVar3) {
    puVar1 = (undefined8 *)*puVar1;
    __3_YAXPEAX_Z();
  }
  __3_YAXPEAX_Z(puVar3);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_168);
  return;
}



/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063f220(undefined8 *param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined8 **ppuVar2;
  undefined8 **ppuVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 auStack_88 [32];
  undefined8 *puStack_68;
  undefined4 uStack_60;
  longlong alStack_58 [2];
  undefined8 *puStack_48;
  undefined8 *puStack_40;
  ulonglong uStack_38;
  
  alStack_58[1] = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  *param_1 = &UNK_1807e4a30;
  param_1[4] = 0xf;
  param_1[3] = 0;
  *(undefined1 *)(param_1 + 1) = 0;
  puStack_48 = param_1;
  puStack_40 = param_3;
  FUN_180577de0(param_1 + 1,&UNK_1807e3d9c,2);
  FUN_180581460(param_1 + 5,param_3);
  *(undefined4 *)(param_1 + 9) = 0;
  param_1[0xe] = 0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  param_1[0x11] = 0;
  *(undefined8 *)((longlong)param_1 + 0x4c) = 0;
  *(undefined8 *)((longlong)param_1 + 0x54) = 0;
  *(undefined8 *)((longlong)param_1 + 0x5c) = 0;
  *(undefined8 *)((longlong)param_1 + 100) = 0;
  *(undefined4 *)((longlong)param_1 + 0x6c) = 0;
  puStack_68 = (undefined8 *)0x0;
  uStack_60 = 0;
  puVar6 = (undefined8 *)FUN_180646c40(alStack_58,&puStack_68);
  puVar1 = (undefined8 *)*puVar6;
  *puVar6 = 0;
  ppuVar2 = (undefined8 **)param_1[0x10];
  puVar6 = puVar1;
  puStack_68 = puVar1;
  if (&puStack_68 < ppuVar2) {
    ppuVar3 = (undefined8 **)param_1[0xf];
    if (ppuVar3 <= &puStack_68) {
      if (ppuVar2 == (undefined8 **)param_1[0x11]) {
        FUN_180646220(param_1 + 0xf);
      }
      puVar1 = (undefined8 *)(param_1[0xf] + ((longlong)&puStack_68 - (longlong)ppuVar3 >> 3) * 8);
      puVar4 = (undefined8 *)param_1[0x10];
      if (puVar4 != (undefined8 *)0x0) {
        uVar5 = *puVar1;
        *puVar1 = 0;
        *puVar4 = uVar5;
        puVar6 = puStack_68;
      }
      goto code_r0x00018063f372;
    }
  }
  if (ppuVar2 == (undefined8 **)param_1[0x11]) {
    FUN_180646220(param_1 + 0xf);
  }
  if ((undefined8 *)param_1[0x10] != (undefined8 *)0x0) {
    puVar6 = (undefined8 *)0x0;
    *(undefined8 *)param_1[0x10] = puVar1;
  }
code_r0x00018063f372:
  param_1[0x10] = param_1[0x10] + 8;
  if (puVar6 != (undefined8 *)0x0) {
    (**(code **)*puVar6)(puVar6,1);
  }
  if (alStack_58[0] != 0) {
    *(undefined **)(alStack_58[0] + 0x20) = &UNK_1807e4858;
    if (*(longlong *)(alStack_58[0] + 0x28) != alStack_58[0] + 0x40) {
      __3_YAXPEAX_Z();
    }
    *(undefined **)(alStack_58[0] + 0x20) = &UNK_1807c9078;
    __3_YAXPEAX_Z(alStack_58[0]);
  }
  if (0xf < (ulonglong)param_3[3]) {
    __3_YAXPEAX_Z(*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_88);
  return;
}


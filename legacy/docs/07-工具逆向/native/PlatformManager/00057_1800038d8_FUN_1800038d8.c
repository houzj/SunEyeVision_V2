
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800038d8(uint *param_1,longlong param_2,longlong param_3,int param_4,longlong param_5)

{
  uint *puVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  int iVar5;
  longlong lVar6;
  undefined1 auStack_68 [32];
  undefined8 uStack_48;
  undefined8 uStack_40;
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  iVar5 = 10;
  if (param_4 == 0xc0) {
    iVar5 = 0xc;
  }
  else if (param_4 == 0x100) {
    iVar5 = 0xe;
  }
  lVar6 = 0x10;
  lVar4 = 0x10;
  puVar1 = param_1;
  do {
    *(byte *)puVar1 = *(byte *)((param_2 - (longlong)param_1) + (longlong)puVar1);
    puVar1 = (uint *)((longlong)puVar1 + 1);
    lVar4 = lVar4 + -1;
  } while (lVar4 != 0);
  if (param_5 != 0) {
    uStack_48 = *(undefined8 *)param_1;
    uStack_40 = *(undefined8 *)(param_1 + 2);
  }
  lVar4 = 4;
  puVar1 = param_1;
  do {
    *puVar1 = *puVar1 ^ *(uint *)(((longlong)iVar5 * 0x10 - (longlong)param_1) + param_3 +
                                 (longlong)puVar1);
    puVar1 = puVar1 + 1;
    lVar4 = lVar4 + -1;
  } while (lVar4 != 0);
  lVar4 = (longlong)(iVar5 + -1);
  if (0 < iVar5 + -1) {
    lVar3 = (lVar4 * 0x10 - (longlong)param_1) + param_3;
    do {
      FUN_180003464(param_1);
      lVar2 = 0x10;
      puVar1 = param_1;
      do {
        *(byte *)puVar1 =
             *(byte *)(((ulonglong)(uint)(byte)*puVar1 & 0xfffffffffffffff0) +
                       (ulonglong)((byte)*puVar1 & 0xf) + 0x180852410) ^ 0x99;
        puVar1 = (uint *)((longlong)puVar1 + 1);
        lVar2 = lVar2 + -1;
      } while (lVar2 != 0);
      lVar2 = 4;
      puVar1 = param_1;
      do {
        *puVar1 = *puVar1 ^ *(uint *)(lVar3 + (longlong)puVar1);
        puVar1 = puVar1 + 1;
        lVar2 = lVar2 + -1;
      } while (lVar2 != 0);
      FUN_180003610(param_1);
      lVar4 = lVar4 + -1;
      lVar3 = lVar3 + -0x10;
    } while (0 < lVar4);
  }
  lVar3 = 4;
  FUN_180003464(param_1);
  lVar4 = 0x10;
  puVar1 = param_1;
  do {
    *(byte *)puVar1 =
         *(byte *)(((ulonglong)(uint)(byte)*puVar1 & 0xfffffffffffffff0) +
                   (ulonglong)((byte)*puVar1 & 0xf) + 0x180852410) ^ 0x99;
    puVar1 = (uint *)((longlong)puVar1 + 1);
    lVar4 = lVar4 + -1;
  } while (lVar4 != 0);
  puVar1 = param_1;
  do {
    *puVar1 = *puVar1 ^ *(uint *)((param_3 - (longlong)param_1) + (longlong)puVar1);
    puVar1 = puVar1 + 1;
    lVar3 = lVar3 + -1;
  } while (lVar3 != 0);
  if (param_5 != 0) {
    lVar4 = (longlong)&uStack_48 - (longlong)param_1;
    param_5 = param_5 - (longlong)param_1;
    do {
      *(byte *)param_1 = (byte)*param_1 ^ *(byte *)(param_5 + (longlong)param_1);
      *(byte *)(param_5 + (longlong)param_1) = *(byte *)(lVar4 + (longlong)param_1);
      param_1 = (uint *)((longlong)param_1 + 1);
      lVar6 = lVar6 + -1;
    } while (lVar6 != 0);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_68);
  return;
}


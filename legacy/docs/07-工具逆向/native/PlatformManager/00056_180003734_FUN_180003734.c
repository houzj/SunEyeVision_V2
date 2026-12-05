
void FUN_180003734(uint *param_1,longlong param_2,longlong param_3,int param_4,undefined1 *param_5)

{
  uint *puVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  int iVar6;
  int iVar7;
  
  iVar6 = 10;
  if (param_4 == 0xc0) {
    iVar6 = 0xc;
  }
  else if (param_4 == 0x100) {
    iVar6 = 0xe;
  }
  lVar2 = 0x10;
  lVar3 = 0x10;
  puVar1 = param_1;
  do {
    *(byte *)puVar1 = *(byte *)((param_2 - (longlong)param_1) + (longlong)puVar1);
    puVar1 = (uint *)((longlong)puVar1 + 1);
    lVar3 = lVar3 + -1;
  } while (lVar3 != 0);
  if (param_5 != (undefined1 *)0x0) {
    lVar3 = 0x10;
    puVar1 = param_1;
    do {
      *(byte *)puVar1 =
           (byte)*puVar1 ^ *(byte *)(((longlong)param_5 - (longlong)param_1) + (longlong)puVar1);
      puVar1 = (uint *)((longlong)puVar1 + 1);
      lVar3 = lVar3 + -1;
    } while (lVar3 != 0);
  }
  lVar4 = 4;
  lVar3 = param_3 - (longlong)param_1;
  puVar1 = param_1;
  do {
    *puVar1 = *puVar1 ^ *(uint *)(lVar3 + (longlong)puVar1);
    puVar1 = puVar1 + 1;
    lVar4 = lVar4 + -1;
  } while (lVar4 != 0);
  iVar7 = 1;
  if (1 < (ulonglong)(longlong)iVar6) {
    lVar4 = (longlong)iVar6 - 1;
    iVar7 = (int)lVar4 + 1;
    do {
      lVar3 = lVar3 + 0x10;
      lVar5 = 0x10;
      puVar1 = param_1;
      do {
        *(byte *)puVar1 =
             *(byte *)(((ulonglong)(uint)(byte)*puVar1 & 0xfffffffffffffff0) +
                       (ulonglong)((byte)*puVar1 & 0xf) + 0x180852310) ^ 0xb4;
        puVar1 = (uint *)((longlong)puVar1 + 1);
        lVar5 = lVar5 + -1;
      } while (lVar5 != 0);
      FUN_1800033c0(param_1);
      FUN_180003534(param_1);
      lVar5 = 4;
      puVar1 = param_1;
      do {
        *puVar1 = *puVar1 ^ *(uint *)((longlong)puVar1 + lVar3);
        puVar1 = puVar1 + 1;
        lVar5 = lVar5 + -1;
      } while (lVar5 != 0);
      lVar4 = lVar4 + -1;
    } while (lVar4 != 0);
  }
  lVar3 = 0x10;
  puVar1 = param_1;
  do {
    *(byte *)puVar1 =
         *(byte *)(((ulonglong)(uint)(byte)*puVar1 & 0xfffffffffffffff0) +
                   (ulonglong)((byte)*puVar1 & 0xf) + 0x180852310) ^ 0xb4;
    puVar1 = (uint *)((longlong)puVar1 + 1);
    lVar3 = lVar3 + -1;
  } while (lVar3 != 0);
  FUN_1800033c0(param_1);
  lVar3 = 4;
  puVar1 = param_1;
  do {
    *puVar1 = *puVar1 ^ *(uint *)((longlong)puVar1 +
                                 ((longlong)iVar7 * 0x10 - (longlong)param_1) + param_3);
    puVar1 = puVar1 + 1;
    lVar3 = lVar3 + -1;
  } while (lVar3 != 0);
  if (param_5 != (undefined1 *)0x0) {
    lVar3 = (longlong)param_1 - (longlong)param_5;
    do {
      *param_5 = param_5[lVar3];
      param_5 = param_5 + 1;
      lVar2 = lVar2 + -1;
    } while (lVar2 != 0);
  }
  return;
}


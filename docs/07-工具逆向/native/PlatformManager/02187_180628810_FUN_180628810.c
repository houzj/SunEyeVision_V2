
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180628810(undefined8 param_1,undefined8 param_2,longlong param_3,ulonglong param_4,
                  ulonglong *param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  undefined1 *puVar5;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  ulonglong uStack_60;
  ulonglong uStack_58;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  longlong lStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uStack_68 = 0x15a7;
    FUN_18057a4b0(uVar3,2,&UNK_1807e1420,&UNK_1807e12e0);
  }
  uStack_28 = 0xf;
  lStack_30 = 0;
  uStack_40 = 0;
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar2 = FUN_1805e8120(0x180879580,param_2);
  if (iVar2 == 0) {
    *param_5 = lStack_30 + 4U;
    if (param_4 < lStack_30 + 4U) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_58 = *param_5;
        uStack_68 = 0x15b6;
        uStack_60 = param_4;
        FUN_18057a4b0(uVar3,4,&UNK_1807e13b8,&UNK_1807e12e0);
      }
      if (0xf < uStack_28) {
        __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
      }
      goto code_r0x000180628a0f;
    }
    puVar5 = &uStack_40;
    if (0xf < uStack_28) {
      puVar5 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
    }
    _snprintf(param_3,param_4 - 1,&UNK_1807e13b0,puVar5);
    if (0xf < uStack_28) {
      __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_60 = CONCAT44(uStack_60._4_4_,iVar2);
      uStack_68 = 0x15af;
      FUN_18057a4b0(uVar3,4,&UNK_1807e13e8,&UNK_1807e12e0);
    }
    if (0xf < uStack_28) {
      __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
    }
    _snprintf(param_3,param_4 - 1,&UNK_1807d7c04,iVar2);
  }
  uVar4 = 0xffffffffffffffff;
  do {
    uVar4 = uVar4 + 1;
  } while (*(char *)(param_3 + uVar4) != '\0');
  *param_5 = uVar4;
code_r0x000180628a0f:
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}


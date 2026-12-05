
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806313c0(undefined8 param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  char cVar1;
  int iVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined1 *puStack_50;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar2 = FUN_1805f6120(0x180879580,&uStack_40);
  if (iVar2 == 0) {
    puVar5 = &uStack_40;
    if (0xf < uStack_28) {
      puVar5 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
    }
    _snprintf(param_2,param_3 + -1,&UNK_1807e12b0,puVar5);
  }
  else {
    _snprintf(param_2,param_3 + -1,&UNK_1807d7c04,iVar2);
  }
  lVar3 = -1;
  do {
    lVar3 = lVar3 + 1;
  } while (*(char *)(param_2 + lVar3) != '\0');
  *param_4 = lVar3;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    puVar5 = &uStack_40;
    if (0xf < uStack_28) {
      puVar5 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
    }
    uVar4 = FUN_18057a310();
    uStack_58 = 0x1bef;
    puStack_50 = puVar5;
    FUN_18057a4b0(uVar4,2,&UNK_1807e2c90,&UNK_1807e2cb0);
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
  return;
}


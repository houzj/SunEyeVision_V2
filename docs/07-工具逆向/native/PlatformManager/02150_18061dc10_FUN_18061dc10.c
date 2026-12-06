
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061dc10(undefined8 param_1,longlong param_2,longlong *param_3,longlong param_4,
                  longlong param_5,longlong *param_6)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  undefined1 auStack_488 [32];
  longlong lStack_468;
  int iStack_460;
  undefined8 uStack_458;
  char acStack_448 [1024];
  ulonglong uStack_48;
  
  uStack_458 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_488;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    lStack_468 = CONCAT44(lStack_468._4_4_,0xd9a);
    FUN_18057a4b0(uVar3,2,&UNK_1807dfa38,&UNK_1807dfa68);
  }
  puVar7 = (undefined8 *)*param_3;
  puVar8 = puVar7;
  if (0xf < (ulonglong)puVar7[3]) {
    puVar8 = (undefined8 *)*puVar7;
  }
  lVar9 = -1;
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (*(char *)((longlong)puVar8 + lVar4) != '\0');
  lVar4 = param_2 + 1 + lVar4;
  if (0xf < (ulonglong)puVar7[3]) {
    puVar7 = (undefined8 *)*puVar7;
  }
  lVar5 = -1;
  do {
    lVar5 = lVar5 + 1;
  } while (*(char *)((longlong)puVar7 + lVar5) != '\0');
  lVar6 = -1;
  do {
    lVar6 = lVar6 + 1;
  } while (*(char *)(param_2 + lVar6) != '\0');
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar2 = FUN_1805d6df0(0x180879580,lVar4,(-1 - (int)lVar5) + (int)lVar6);
  if (iVar2 == 0) {
    acStack_448[0] = '\0';
    func_0x000180746610(acStack_448 + 1,0,0x3ff);
    lStack_468 = lVar4;
    _snprintf(acStack_448,0x3ff,&UNK_1807df5b0,0x7d1);
    lVar4 = -1;
    do {
      lVar6 = lVar4 + 1;
      lVar5 = lVar4 + 1;
      lVar4 = lVar6;
    } while (acStack_448[lVar5] != '\0');
    FUN_1806203a0(param_1,acStack_448,lVar6,1);
    _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      lStack_468 = CONCAT44(lStack_468._4_4_,0xda4);
      FUN_18057a4b0(uVar3,4,&UNK_1807df9f0,&UNK_1807dfa68);
    }
    _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar2);
  }
  do {
    lVar9 = lVar9 + 1;
  } while (*(char *)(lVar9 + param_4) != '\0');
  *param_6 = lVar9;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    lStack_468 = CONCAT44(lStack_468._4_4_,0xdb0);
    iStack_460 = iVar2;
    FUN_18057a4b0(uVar3,2,&UNK_1807df9b8,&UNK_1807dfa68);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_488);
  return;
}


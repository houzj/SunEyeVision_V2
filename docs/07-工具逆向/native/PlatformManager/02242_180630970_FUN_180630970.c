
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180630970(undefined8 param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined *puStack_70;
  undefined1 auStack_68 [8];
  longlong *plStack_60;
  undefined8 uStack_58;
  undefined8 auStack_50 [2];
  longlong lStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    uStack_78 = 0x1b3f;
    FUN_18057a4b0(uVar5,2,&UNK_1807e2af0,&UNK_1807e2b18);
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar6 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_68);
  FUN_1805b76f0(*puVar6,auStack_50);
  lVar7 = -1;
  if (plStack_60 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_60 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_60)(plStack_60);
      LOCK();
      piVar2 = (int *)((longlong)plStack_60 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_60 + 8))(plStack_60);
      }
    }
  }
  if (lStack_40 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_78 = 0x1b47;
      FUN_18057a4b0(uVar5,4,&UNK_1807e2bc0,&UNK_1807e2b18);
    }
    iVar4 = -0x1ffffdfd;
  }
  else {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar4 = FUN_1805f5930(0x180879580,auStack_50);
    if (iVar4 == 0) {
      if (0xf < uStack_38) {
        __3_YAXPEAX_Z(auStack_50[0]);
      }
      _snprintf(param_2,param_3 + -1,&UNK_1807d7774);
      goto code_r0x000180630b60;
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      puStack_70 = &UNK_1807e2b40;
      uStack_78 = 0x1b4c;
      FUN_18057a4b0(uVar5,4,&UNK_1807cc748,&UNK_1807e2b18);
    }
  }
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(auStack_50[0]);
  }
  _snprintf(param_2,param_3 + -1,&UNK_1807d7c04,iVar4);
code_r0x000180630b60:
  do {
    lVar7 = lVar7 + 1;
  } while (*(char *)(param_2 + lVar7) != '\0');
  *param_4 = lVar7;
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}


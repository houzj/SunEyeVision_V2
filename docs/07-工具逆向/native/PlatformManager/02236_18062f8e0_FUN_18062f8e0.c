
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062f8e0(longlong param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  longlong lStack_90;
  undefined1 auStack_88 [8];
  longlong *plStack_80;
  undefined8 uStack_78;
  undefined8 auStack_70 [2];
  longlong lStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar6 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_88);
  FUN_1805b76f0(*puVar6,auStack_70);
  lVar8 = -1;
  if (plStack_80 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_80 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_80)(plStack_80);
      LOCK();
      piVar2 = (int *)((longlong)plStack_80 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_80 + 8))(plStack_80);
      }
    }
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  EnterCriticalSection(0x1808f6a18);
  iVar4 = iRam00000001808f6a48;
  LeaveCriticalSection(0x1808f6a18);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  EnterCriticalSection(0x1808f6940);
  iVar3 = iRam00000001808f6970;
  LeaveCriticalSection(0x1808f6940);
  if (((lStack_60 == 0) && (iVar4 == 0)) && (iVar3 < 2)) {
    _snprintf(param_2,param_3 + -1,&UNK_1807e29d4);
  }
  else {
    _snprintf(param_2,param_3 + -1,&UNK_1807d7d24,*(undefined1 *)(param_1 + 0x7fc20));
  }
  do {
    lVar8 = lVar8 + 1;
  } while (*(char *)(param_2 + lVar8) != '\0');
  *param_4 = lVar8;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar7 = FUN_18057a310();
    uStack_98 = 0x1ad7;
    lStack_90 = param_2;
    FUN_18057a4b0(uVar7,2,&UNK_1807e2988,&UNK_1807e29a8);
  }
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(auStack_70[0]);
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_b8);
  return;
}


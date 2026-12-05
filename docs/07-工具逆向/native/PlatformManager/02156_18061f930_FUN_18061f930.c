
int FUN_18061f930(undefined8 param_1,longlong param_2,int param_3,longlong *param_4,longlong param_5
                 ,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807cf910,&UNK_1807dfe80,0xfbc);
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar4 = FUN_18069afd0(0x1808f6a10);
  lVar10 = -1;
  if (iVar4 < 1) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807dfe48,&UNK_1807dfe80,0xfc7);
    }
    iVar4 = -0x1ffffcfc;
  }
  else {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    EnterCriticalSection(0x1808f6940);
    iVar4 = iRam00000001808f6970;
    LeaveCriticalSection(0x1808f6940);
    if (iVar4 < 1) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807dfe10,&UNK_1807dfe80,0xfcf);
      }
      iVar4 = -0x1ffffcea;
    }
    else {
      puVar8 = (undefined8 *)*param_4;
      puVar9 = puVar8;
      if (0xf < (ulonglong)puVar8[3]) {
        puVar9 = (undefined8 *)*puVar8;
      }
      lVar7 = -1;
      do {
        lVar6 = lVar7;
        lVar7 = lVar6 + 1;
      } while (*(char *)((longlong)puVar9 + lVar7) != '\0');
      if (0xf < (ulonglong)puVar8[3]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (*(char *)((longlong)puVar8 + lVar7) != '\0');
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar8 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_30);
      iVar4 = FUN_1805b5910(*puVar8,lVar6 + 2 + param_2,(param_3 - (int)lVar7) + -1);
      if (plStack_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_28)(plStack_28);
          LOCK();
          piVar2 = (int *)((longlong)plStack_28 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_28 + 8))(plStack_28);
          }
        }
      }
      if (iVar4 == 0) {
        _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
        goto code_r0x00018061fba0;
      }
    }
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar4);
code_r0x00018061fba0:
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_5 + lVar10) != '\0');
  *param_7 = lVar10;
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807cf9c0,&UNK_1807dfe80,0xfdb);
  }
  return iVar4;
}



/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806328c0(undefined8 param_1,longlong *param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined *puStack_60;
  longlong lStack_58;
  longlong *plStack_50;
  undefined8 uStack_48;
  char acStack_40 [32];
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  lVar3 = *param_2;
  lVar10 = -1;
  if ((ulonglong)(param_2[1] - lVar3 >> 5) < 2) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_60 = &UNK_1807e2dc0;
      uStack_68 = 0x1c70;
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2eb0);
    }
    iVar7 = -0x1fffffff;
  }
  else {
    puVar9 = (undefined8 *)(lVar3 + 0x20);
    if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar6 = atoi(puVar9);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&lStack_58,uVar6);
    if (lStack_58 == 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_60 = &UNK_1807e1128;
        uStack_68 = 0x1c74;
        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2eb0);
      }
      iVar7 = -0x1ffffcfe;
    }
    else {
      iVar7 = FUN_180656c70(lStack_58,param_3);
      plVar4 = plStack_50;
      if (iVar7 == 0) {
        if (plStack_50 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_50 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_50)(plStack_50);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_50 + 8))();
            }
          }
        }
        goto code_r0x000180632b0b;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_60 = &UNK_1807e2e90;
        uStack_68 = 0x1c77;
        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2eb0);
      }
    }
    plVar4 = plStack_50;
    if (plStack_50 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_50 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_50)(plStack_50);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_50 + 8))();
        }
      }
    }
  }
  acStack_40[0] = '\0';
  acStack_40[1] = '\0';
  acStack_40[2] = '\0';
  acStack_40[3] = '\0';
  acStack_40[4] = '\0';
  acStack_40[5] = '\0';
  acStack_40[6] = '\0';
  acStack_40[7] = '\0';
  acStack_40[8] = '\0';
  acStack_40[9] = '\0';
  acStack_40[10] = '\0';
  acStack_40[0xb] = '\0';
  acStack_40[0xc] = '\0';
  acStack_40[0xd] = '\0';
  acStack_40[0xe] = '\0';
  acStack_40[0xf] = '\0';
  acStack_40[0x10] = '\0';
  acStack_40[0x11] = '\0';
  acStack_40[0x12] = '\0';
  acStack_40[0x13] = '\0';
  acStack_40[0x14] = '\0';
  acStack_40[0x15] = '\0';
  acStack_40[0x16] = '\0';
  acStack_40[0x17] = '\0';
  acStack_40[0x18] = '\0';
  acStack_40[0x19] = '\0';
  acStack_40[0x1a] = '\0';
  acStack_40[0x1b] = '\0';
  acStack_40[0x1c] = '\0';
  acStack_40[0x1d] = '\0';
  acStack_40[0x1e] = '\0';
  acStack_40[0x1f] = 0;
  _snprintf(acStack_40,0x1f,&UNK_1807d7c04,iVar7);
  if (acStack_40[0] == '\0') {
    lVar11 = 0;
  }
  else {
    do {
      lVar11 = lVar10 + 1;
      lVar3 = lVar10 + 1;
      lVar10 = lVar11;
    } while (acStack_40[lVar3] != '\0');
  }
  FUN_180577de0(param_3,acStack_40,lVar11);
code_r0x000180632b0b:
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}


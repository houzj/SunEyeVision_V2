
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e77d0(longlong param_1,longlong *param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  undefined *puVar11;
  longlong lVar12;
  undefined1 auStack_d8 [32];
  uint uStack_b8;
  undefined8 *puStack_b0;
  longlong lStack_a8;
  longlong *plStack_a0;
  undefined4 uStack_98;
  longlong lStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined1 auStack_70 [8];
  longlong *plStack_68;
  undefined1 auStack_60 [8];
  longlong *plStack_58;
  char acStack_50 [16];
  ulonglong uStack_40;
  longlong lVar13;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (*param_2 == param_2[1]) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_b8 = 0x18cb;
      FUN_18057a4b0(uVar6,4,&UNK_1807d9660,&UNK_1807d96f8);
    }
  }
  else {
    uStack_98 = 0;
    acStack_50[0] = '\0';
    acStack_50[1] = '\0';
    acStack_50[2] = '\0';
    acStack_50[3] = '\0';
    acStack_50[4] = '\0';
    acStack_50[5] = '\0';
    acStack_50[6] = '\0';
    acStack_50[7] = '\0';
    acStack_50[8] = '\0';
    acStack_50[9] = '\0';
    acStack_50[10] = '\0';
    acStack_50[0xb] = '\0';
    acStack_50[0xc] = '\0';
    acStack_50[0xd] = '\0';
    acStack_50[0xe] = '\0';
    acStack_50[0xf] = '\0';
    FUN_180577de0(param_3,&UNK_1807d7da4,3);
    lStack_90 = 0;
    plStack_88 = (longlong *)0x0;
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar7 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_60);
    uStack_80 = (**(code **)(*(longlong *)*puVar7 + 0x60))();
    if (plStack_58 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_58 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_58)(plStack_58);
        LOCK();
        piVar2 = (int *)((longlong)plStack_58 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_58 + 8))(plStack_58);
        }
      }
    }
    puVar7 = (undefined8 *)*param_2;
    if (puVar7 != (undefined8 *)param_2[1]) {
      do {
        puVar9 = puVar7;
        if (0xf < (ulonglong)puVar7[3]) {
          puVar9 = (undefined8 *)*puVar7;
        }
        iVar5 = atoi(puVar9);
        if (iVar5 - 10000U < 999) {
          cVar4 = FUN_1805f7c60(param_1,iVar5);
          uStack_b8 = (cVar4 != '\0') + 1;
        }
        else if (iVar5 - 21000U < 999) {
          cVar4 = FUN_18069aac0(param_1 + 0x7d490,iVar5);
          uStack_b8 = (cVar4 != '\0') + 1;
        }
        else if (iVar5 - 0x18a88U < 4000) {
          cVar4 = FUN_18069aac0(uStack_80,iVar5);
          uStack_b8 = (cVar4 != '\0') + 1;
        }
        else {
          plVar8 = (longlong *)FUN_1805d6520(param_1,auStack_70);
          plVar1 = plStack_88;
          lStack_a8 = 0;
          if (&lStack_a8 == plVar8) {
            plVar10 = (longlong *)0x0;
          }
          else {
            plVar10 = (longlong *)plVar8[1];
            plVar8[1] = 0;
            lStack_a8 = *plVar8;
            *plVar8 = 0;
          }
          plStack_a0 = plStack_88;
          lStack_90 = lStack_a8;
          if (plStack_88 != (longlong *)0x0) {
            LOCK();
            plVar8 = plStack_88 + 1;
            *(int *)plVar8 = (int)*plVar8 + -1;
            UNLOCK();
            if ((int)*plVar8 == 0) {
              puVar9 = (undefined8 *)*plStack_88;
              plStack_88 = plVar10;
              (*(code *)*puVar9)();
              LOCK();
              piVar2 = (int *)((longlong)plVar1 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar10 = plStack_88;
              if (*piVar2 == 0) {
                (**(code **)(*plStack_a0 + 8))();
                plVar10 = plStack_88;
              }
            }
          }
          plStack_88 = plVar10;
          plVar1 = plStack_68;
          if (plStack_68 != (longlong *)0x0) {
            LOCK();
            plVar8 = plStack_68 + 1;
            *(int *)plVar8 = (int)*plVar8 + -1;
            UNLOCK();
            if ((int)*plVar8 == 0) {
              (**(code **)*plStack_68)();
              LOCK();
              piVar2 = (int *)((longlong)plVar1 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar1 + 8))();
              }
            }
          }
          if (lStack_a8 == 0) {
            cVar4 = FUN_18057a5b0(4);
            if (cVar4 != '\0') {
              uVar6 = FUN_18057a310();
              puStack_b0 = (undefined8 *)CONCAT44(puStack_b0._4_4_,iVar5);
              uStack_b8 = 0x18ee;
              FUN_18057a4b0(uVar6,4,&UNK_1807d9640,&UNK_1807d96f8);
            }
            break;
          }
          uStack_b8 = (uint)(*(char *)(lStack_a8 + 0x210) != '\0');
        }
        puVar11 = &UNK_1807d97c0;
        if (puVar7 == (undefined8 *)*param_2) {
          puVar11 = &UNK_1807d97b8;
        }
        _snprintf(acStack_50,0xf,puVar11,iVar5);
        if (acStack_50[0] == '\0') {
          lVar12 = 0;
        }
        else {
          lVar13 = -1;
          do {
            lVar12 = lVar13 + 1;
            lVar3 = lVar13 + 1;
            lVar13 = lVar12;
          } while (acStack_50[lVar3] != '\0');
        }
        FUN_180581e20(param_3,acStack_50,lVar12);
        puVar7 = puVar7 + 4;
      } while (puVar7 != (undefined8 *)param_2[1]);
    }
    cVar4 = FUN_18057a5b0(1);
    if (cVar4 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_b8 = 0x1900;
      puStack_b0 = param_3;
      FUN_18057a4b0(0x180879360,1,&UNK_1807d9728,&UNK_1807d96f8);
    }
    plVar1 = plStack_88;
    if (plStack_88 != (longlong *)0x0) {
      LOCK();
      plVar8 = plStack_88 + 1;
      *(int *)plVar8 = (int)*plVar8 + -1;
      UNLOCK();
      if ((int)*plVar8 == 0) {
        (**(code **)*plStack_88)(plStack_88);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_88 + 8))();
        }
      }
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}


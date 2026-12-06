
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18012f200(undefined8 param_1,int param_2,int *param_3)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  bool bVar6;
  undefined1 auVar7 [16];
  longlong *plVar8;
  char cVar9;
  int iVar10;
  int iVar11;
  undefined8 uVar12;
  undefined4 *puVar13;
  int *piVar14;
  longlong lVar15;
  undefined8 uVar16;
  int *piVar17;
  ulonglong uVar18;
  uint uVar19;
  char *pcVar21;
  undefined1 auStack_1e8 [32];
  undefined8 *local_1c8;
  int local_1c0;
  int local_1b8 [2];
  undefined1 local_1b0 [8];
  undefined1 local_1a8 [8];
  longlong *local_1a0;
  longlong local_198;
  longlong *local_190;
  ulonglong local_188;
  longlong local_180;
  longlong *local_178;
  longlong local_170;
  longlong *local_168;
  undefined4 local_160 [2];
  undefined8 local_158;
  undefined8 local_150;
  undefined8 local_148;
  undefined8 local_140;
  undefined8 local_138 [2];
  undefined8 local_128;
  undefined1 local_120 [8];
  undefined1 local_118 [8];
  longlong local_110;
  longlong *local_108;
  undefined1 local_100 [16];
  undefined1 local_f0 [8];
  undefined8 local_e8;
  undefined1 local_e0 [8];
  undefined1 local_d8 [16];
  undefined1 local_c8 [32];
  undefined1 local_a8 [32];
  int local_88 [16];
  ulonglong local_48;
  ulonglong uVar20;
  
  local_e8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1e8;
  uVar18 = 0;
  local_1a0 = (longlong *)0x0;
  local_198 = 0;
  local_1a0 = (longlong *)FUN_180079120(&local_1a0);
  local_148 = 0;
  local_140 = 0;
  local_148 = FUN_180079120(&local_148);
  local_158 = 0;
  local_150 = 0;
  local_158 = FUN_180079120(&local_158);
  local_190 = (longlong *)0x0;
  local_188 = 0;
  local_190 = (longlong *)FUN_180079120(&local_190);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_180,param_2);
  plVar5 = local_178;
  if (local_180 == 0) {
    if (local_178 != (longlong *)0x0) {
      LOCK();
      plVar3 = local_178 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*local_178)(local_178);
        LOCK();
        piVar17 = (int *)((longlong)plVar5 + 0xc);
        *piVar17 = *piVar17 + -1;
        UNLOCK();
        if (*piVar17 == 0) {
          (**(code **)(*local_178 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_170,param_2);
    plVar5 = local_168;
    if (local_170 != 0) {
      if (local_168 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_168 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*local_168)(local_168);
          LOCK();
          piVar17 = (int *)((longlong)plVar5 + 0xc);
          *piVar17 = *piVar17 + -1;
          UNLOCK();
          if (*piVar17 == 0) {
            (**(code **)(*local_168 + 8))();
          }
        }
      }
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      local_1c8 = &local_158;
      FUN_1801120c0(&DAT_1802b2890,param_2,&local_1a0,&local_148);
      goto LAB_18012f48e;
    }
    if (local_168 != (longlong *)0x0) {
      LOCK();
      plVar3 = local_168 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*local_168)(local_168);
        LOCK();
        piVar17 = (int *)((longlong)plVar5 + 0xc);
        *piVar17 = *piVar17 + -1;
        UNLOCK();
        if (*piVar17 == 0) {
          (**(code **)(*local_168 + 8))();
        }
      }
    }
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 != '\0') {
      uVar12 = FUN_18001db50();
      local_1c8 = (undefined8 *)CONCAT44(local_1c8._4_4_,0x1129);
      pcVar21 = "[%s@%d] Input id %d is not procedure or group";
LAB_18012f4bc:
      local_1c0 = param_2;
      FUN_180015b40(uVar12,4,pcVar21,"CUserModuleDelegate::GetInnerErrorModuleList");
    }
  }
  else {
    if (local_178 != (longlong *)0x0) {
      LOCK();
      plVar3 = local_178 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*local_178)(local_178);
        LOCK();
        piVar17 = (int *)((longlong)plVar5 + 0xc);
        *piVar17 = *piVar17 + -1;
        UNLOCK();
        if (*piVar17 == 0) {
          (**(code **)(*local_178 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    local_1c8 = &local_158;
    FUN_180112290(&DAT_1802b2890,param_2,&local_1a0,&local_148);
LAB_18012f48e:
    plVar5 = local_1a0;
    if (local_198 != 0) {
      plVar3 = (longlong *)*local_1a0;
      while (plVar3 != plVar5) {
        uVar2 = *(undefined4 *)((longlong)plVar3 + 0x1c);
        local_160[0] = uVar2;
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_18010aa90(&DAT_1802b2890,&local_110,uVar2);
        if ((local_110 != 0) && (*(int *)(local_110 + 0x84) == 3)) {
          local_1c8 = (undefined8 *)CONCAT71(local_1c8._1_7_,DAT_1802b2205);
          FUN_180071bb0(&local_190,local_d8,0,local_160);
        }
        plVar4 = local_108;
        if (local_108 != (longlong *)0x0) {
          LOCK();
          plVar8 = local_108 + 1;
          lVar15 = *plVar8;
          *(int *)plVar8 = (int)*plVar8 + -1;
          UNLOCK();
          if ((int)lVar15 == 1) {
            (**(code **)*local_108)(local_108);
            LOCK();
            piVar17 = (int *)((longlong)plVar4 + 0xc);
            iVar10 = *piVar17;
            *piVar17 = *piVar17 + -1;
            UNLOCK();
            if (iVar10 == 1) {
              (**(code **)(*local_108 + 8))();
            }
          }
        }
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          plVar4 = (longlong *)plVar3[2];
          if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
            cVar9 = *(char *)(*plVar4 + 0x19);
            plVar3 = plVar4;
            plVar4 = (longlong *)*plVar4;
            while (cVar9 == '\0') {
              cVar9 = *(char *)(*plVar4 + 0x19);
              plVar3 = plVar4;
              plVar4 = (longlong *)*plVar4;
            }
          }
          else {
            cVar9 = *(char *)(plVar3[1] + 0x19);
            plVar8 = (longlong *)plVar3[1];
            plVar4 = plVar3;
            while ((plVar3 = plVar8, cVar9 == '\0' && (plVar4 == (longlong *)plVar3[2]))) {
              cVar9 = *(char *)(plVar3[1] + 0x19);
              plVar8 = (longlong *)plVar3[1];
              plVar4 = plVar3;
            }
          }
        }
      }
      FUN_180070870(local_138);
      auVar7._8_8_ = 0;
      auVar7._0_8_ = local_188;
      uVar12 = SUB168(ZEXT816(4) * auVar7,0);
      if (SUB168(ZEXT816(4) * auVar7,8) != 0) {
        uVar12 = 0xffffffffffffffff;
      }
      puVar13 = (undefined4 *)thunk_FUN_1801e90b0(uVar12,&DAT_1802b1a11);
      uVar20 = local_188;
      if (puVar13 == (undefined4 *)0x0) {
        cVar9 = FUN_18001dbc0(4);
        if (cVar9 != '\0') {
          uVar12 = FUN_18001db50();
          local_1c8 = (undefined8 *)CONCAT44(local_1c8._4_4_,0x1149);
          FUN_180015b40(uVar12,4,"[%s@%d] Alloc memory fail",
                        "CUserModuleDelegate::GetInnerErrorModuleList");
        }
        iVar10 = -0x1ffffffd;
      }
      else {
        plVar5 = (longlong *)*local_190;
        puVar1 = puVar13;
        while (plVar5 != local_190) {
          *puVar1 = *(undefined4 *)((longlong)plVar5 + 0x1c);
          puVar1 = puVar1 + 1;
          if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
            plVar3 = (longlong *)plVar5[2];
            if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
              cVar9 = *(char *)(*plVar3 + 0x19);
              plVar5 = plVar3;
              plVar3 = (longlong *)*plVar3;
              while (cVar9 == '\0') {
                cVar9 = *(char *)(*plVar3 + 0x19);
                plVar5 = plVar3;
                plVar3 = (longlong *)*plVar3;
              }
            }
            else {
              cVar9 = *(char *)(plVar5[1] + 0x19);
              plVar4 = (longlong *)plVar5[1];
              plVar3 = plVar5;
              while ((plVar5 = plVar4, cVar9 == '\0' && (plVar3 == (longlong *)plVar5[2]))) {
                cVar9 = *(char *)(plVar5[1] + 0x19);
                plVar4 = (longlong *)plVar5[1];
                plVar3 = plVar5;
              }
            }
          }
        }
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        iVar10 = FUN_18010c8e0(&DAT_1802b2890,puVar13,uVar20 & 0xffffffff,local_138[0]);
        operator_delete__(puVar13);
        if (iVar10 == 0) {
          piVar17 = local_88;
          uVar20 = uVar18;
          do {
            bVar6 = false;
            uVar12 = FUN_18001efe0(local_138);
            FUN_18001ee00(uVar12,local_1b0);
            FUN_18001ee10(uVar12,local_118);
            cVar9 = FUN_18001eff0(local_1b0,local_118);
            while (cVar9 != '\0') {
              piVar14 = (int *)FUN_180020df0(local_1b0);
              lVar15 = FUN_18006dec0(piVar14 + 2);
              if (lVar15 == 0) {
                local_1b8[0] = *piVar14;
                *piVar17 = local_1b8[0];
                uVar19 = (int)uVar20 + 1;
                uVar20 = (ulonglong)uVar19;
                piVar17 = piVar17 + 1;
                bVar6 = (int)uVar19 < 0x10;
                break;
              }
              FUN_18001f1a0(local_1b0);
              cVar9 = FUN_18001eff0(local_1b0,local_118);
            }
            uVar12 = FUN_18001efe0(local_138);
            FUN_18006e5a0(uVar12,local_1b8);
            uVar12 = FUN_18001efe0(local_138);
            FUN_18001ee00(uVar12,local_1a8);
            FUN_18001ee10(uVar12,local_120);
            cVar9 = FUN_18001eff0(local_1a8,local_120);
            while (cVar9 != '\0') {
              lVar15 = FUN_180020df0(local_1a8);
              lVar15 = lVar15 + 8;
              FUN_18006e050(lVar15,&local_128,local_1b8);
              uVar12 = FUN_18001ee10(lVar15,local_f0);
              cVar9 = FUN_18001eff0(&local_128,uVar12);
              if (cVar9 != '\0') {
                FUN_18006fef0(lVar15,local_e0,local_128);
              }
              FUN_18001f1a0(local_1a8);
              cVar9 = FUN_18001eff0(local_1a8,local_120);
            }
          } while (bVar6);
          iVar10 = (int)uVar20;
          *param_3 = iVar10;
          if (0 < iVar10) {
            piVar17 = param_3 + 2;
            uVar20 = uVar18;
            do {
              iVar11 = local_88[uVar18];
              uVar12 = FUN_18008e6f0();
              FUN_18010aa90(uVar12,local_100,iVar11);
              piVar17[-1] = iVar11;
              uVar12 = FUN_18001efe0(local_100);
              iVar11 = FUN_18001eac0(uVar12);
              *piVar17 = iVar11;
              uVar16 = FUN_18001ec90();
              iVar11 = (int)uVar20;
              uVar16 = FUN_180006450(uVar16);
              FUN_18011bda0(param_3 + (longlong)iVar11 * 0x56 + 0x13,&DAT_18021dae0,uVar16);
              FUN_1800062c0(local_a8);
              uVar12 = FUN_18001ec50(uVar12,local_c8);
              uVar12 = FUN_180006450(uVar12);
              FUN_18012ff90(param_3 + (longlong)iVar11 * 0x56 + 3,&DAT_18021dae0,uVar12);
              FUN_1800062c0(local_c8);
              FUN_18001d910(local_100);
              uVar20 = (ulonglong)(iVar11 + 1);
              uVar18 = uVar18 + 1;
              piVar17 = piVar17 + 0x56;
            } while ((longlong)uVar18 < (longlong)iVar10);
          }
          iVar10 = 0;
        }
        else {
          cVar9 = FUN_18001dbc0(4);
          if (cVar9 != '\0') {
            uVar12 = FUN_18001db50();
            local_1c8 = (undefined8 *)CONCAT44(local_1c8._4_4_,0x115b);
            local_1c0 = iVar10;
            FUN_180015b40(uVar12,4,"[%s@%d] GetNodesDependency fail, nRet = %x",
                          "CUserModuleDelegate::GetInnerErrorModuleList");
          }
        }
      }
      FUN_18001d910(local_138);
      goto LAB_18012f9bd;
    }
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 != '\0') {
      uVar12 = FUN_18001db50();
      local_1c8 = (undefined8 *)CONCAT44(local_1c8._4_4_,0x112f);
      pcVar21 = "[%s@%d] No module in id %d ";
      goto LAB_18012f4bc;
    }
  }
  iVar10 = -0x1ffffcee;
LAB_18012f9bd:
  FUN_180061590(&local_190);
  FUN_180061590(&local_158);
  FUN_180061590(&local_148);
  FUN_180061590(&local_1a0);
  return iVar10;
}


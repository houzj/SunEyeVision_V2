
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1800442e0(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  double dVar8;
  double dVar9;
  longlong lVar10;
  undefined8 *puVar11;
  char cVar12;
  BOOL BVar13;
  int iVar14;
  longlong lVar15;
  undefined8 uVar16;
  HANDLE pvVar17;
  longlong *plVar18;
  undefined1 *puVar19;
  longlong lVar20;
  longlong lVar21;
  undefined4 local_res18 [2];
  undefined1 auStack_2a8 [32];
  longlong *local_288;
  undefined1 *local_280;
  longlong *local_278;
  longlong *local_270;
  longlong local_268;
  longlong *local_260;
  undefined1 *local_258;
  longlong local_250;
  longlong local_248;
  undefined1 local_240 [8];
  longlong *local_238;
  undefined1 local_230 [24];
  undefined8 local_218;
  longlong *local_210;
  undefined8 local_208;
  undefined1 local_200 [32];
  undefined1 local_1e0 [8];
  undefined1 local_1d8 [40];
  longlong *local_1b0;
  undefined1 local_1a0;
  undefined7 uStack_19f;
  undefined8 local_190;
  ulonglong local_188;
  char local_178 [272];
  ulonglong local_68;
  
  local_208 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStack_2a8;
  local_res18[0] = param_3;
  cVar12 = FUN_180057f30();
  if (cVar12 == '\0') {
    *(undefined1 *)(param_1 + 0x23) = 1;
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    lVar15 = FUN_18010c770(&DAT_1802b2890);
    if ((int)lVar15 == 0) {
      FUN_180070870(&local_278);
      FUN_180070910(&local_268);
      FUN_1800709d0(local_240,local_res18);
      if ((local_278 == (longlong *)0x0) || (local_268 == 0)) {
        cVar12 = FUN_18001dbc0(4);
        if (cVar12 != '\0') {
          uVar16 = FUN_18001db50();
          local_288 = (longlong *)CONCAT44(local_288._4_4_,0x487);
          FUN_180015b40(uVar16,4,"[%s@%d] Alloc memory fail","CControlDelegate::BatchRunNodesSelf");
        }
        *(undefined1 *)(param_1 + 0x23) = 0;
        lVar15 = 0xe0000003;
      }
      else {
        dVar9 = (double)FUN_18008f940();
        plVar18 = local_278;
        uVar16 = FUN_18008e6f0();
        FUN_18010c8e0(uVar16,param_2,param_3,plVar18);
        dVar8 = (double)FUN_18008f940();
        cVar12 = FUN_18001dbc0(2);
        if (cVar12 != '\0') {
          uVar16 = FUN_18001db50();
          local_288 = (longlong *)CONCAT44(local_288._4_4_,0x492);
          local_280 = (undefined1 *)(dVar8 - dVar9);
          FUN_180015b40(uVar16,2,"[%s@%d] GetNodesSubTopology consum time %lf ms",
                        "CControlDelegate::BatchRunNodesSelf");
        }
        local_188 = 0xf;
        lVar15 = 0;
        local_190 = 0;
        local_1a0 = 0;
        FUN_180006300(&local_1a0,"NodesDependency:",0x10);
        puVar2 = (undefined8 *)*local_278;
        for (puVar3 = (undefined8 *)*puVar2; puVar3 != puVar2; puVar3 = (undefined8 *)*puVar3) {
          sprintf_s(local_178,0x104,"\n    Module %d:");
          lVar21 = lVar15;
          if (local_178[0] != '\0') {
            lVar20 = -1;
            do {
              lVar10 = lVar20 + 1;
              lVar21 = lVar20 + 1;
              lVar20 = lVar20 + 1;
            } while (local_178[lVar10] != '\0');
          }
          FUN_18001f5e0(&local_1a0,local_178,lVar21);
          puVar4 = (undefined8 *)puVar3[3];
          puVar5 = (undefined8 *)*puVar4;
          while (puVar5 != puVar4) {
            sprintf_s(local_178,0x104,"  %d");
            lVar21 = lVar15;
            if (local_178[0] != '\0') {
              lVar20 = -1;
              do {
                lVar10 = lVar20 + 1;
                lVar21 = lVar20 + 1;
                lVar20 = lVar20 + 1;
              } while (local_178[lVar10] != '\0');
            }
            FUN_18001f5e0(&local_1a0,local_178,lVar21);
            if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
              puVar6 = (undefined8 *)puVar5[2];
              if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
                cVar12 = *(char *)((longlong)*puVar6 + 0x19);
                puVar5 = puVar6;
                puVar6 = (undefined8 *)*puVar6;
                while (cVar12 == '\0') {
                  cVar12 = *(char *)((longlong)*puVar6 + 0x19);
                  puVar5 = puVar6;
                  puVar6 = (undefined8 *)*puVar6;
                }
              }
              else {
                cVar12 = *(char *)((longlong)puVar5[1] + 0x19);
                puVar11 = (undefined8 *)puVar5[1];
                puVar6 = puVar5;
                while ((puVar5 = puVar11, cVar12 == '\0' && (puVar6 == (undefined8 *)puVar5[2]))) {
                  cVar12 = *(char *)((longlong)puVar5[1] + 0x19);
                  puVar11 = (undefined8 *)puVar5[1];
                  puVar6 = puVar5;
                }
              }
            }
          }
        }
        cVar12 = FUN_18001dbc0(2);
        if (cVar12 != '\0') {
          puVar19 = &local_1a0;
          if (0xf < local_188) {
            puVar19 = (undefined1 *)CONCAT71(uStack_19f,local_1a0);
          }
          uVar16 = FUN_18001db50();
          local_288 = (longlong *)CONCAT44(local_288._4_4_,0x4a2);
          local_280 = puVar19;
          FUN_180015b40(uVar16,2,"[%s@%d] %s","CControlDelegate::BatchRunNodesSelf");
        }
        if (*(longlong *)(param_1 + 0x558) == 0) {
          pvVar17 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCWSTR)0x0);
          *(HANDLE *)(param_1 + 0x558) = pvVar17;
        }
        BVar13 = ResetEvent(*(HANDLE *)(param_1 + 0x558));
        if (BVar13 == 0) {
          GetLastError();
        }
        if (*(char *)(param_1 + 0x22) == '\0') {
          cVar12 = FUN_18001dbc0(2);
          if (cVar12 != '\0') {
            uVar16 = FUN_18001db50();
            local_288 = (longlong *)CONCAT44(local_288._4_4_,0x4b6);
            FUN_180015b40(uVar16,2,"[%s@%d] BatchRunModuleSelf Start",
                          "CControlDelegate::BatchRunNodesSelf");
          }
          local_248 = local_268;
          iVar14 = _Mtx_lock(local_268);
          if (iVar14 != 0) {
            std::_Throw_C_error(iVar14);
          }
          puVar2 = (undefined8 *)*local_278;
          for (puVar3 = (undefined8 *)*puVar2; puVar3 != puVar2; puVar3 = (undefined8 *)*puVar3) {
            if (puVar3[4] == 0) {
              local_258 = local_200;
              local_280 = local_240;
              local_288 = &local_268;
              local_250 = param_1;
              uVar16 = FUN_180070a70(local_1e0);
              plVar18 = (longlong *)FUN_180070b40(local_200,uVar16);
              local_210 = plVar18;
              if ((DAT_1802b3980 & 1) == 0) {
                DAT_1802b3980 = DAT_1802b3980 | 1;
                FUN_18015adb0();
                atexit(FUN_180202e30);
              }
              local_258 = local_230;
              local_218 = 0;
              FUN_1800f3f70(local_230,plVar18);
              FUN_1800fbd60(&DAT_1802b3a10,local_230);
              plVar7 = (longlong *)plVar18[3];
              if (plVar7 != (longlong *)0x0) {
                (**(code **)(*plVar7 + 0x20))(plVar7,plVar7 != plVar18);
                plVar18[3] = 0;
              }
              plVar7 = (longlong *)plVar18[3];
              if (plVar7 != (longlong *)0x0) {
                (**(code **)(*plVar7 + 0x20))(plVar7,plVar7 != plVar18);
                plVar18[3] = 0;
              }
              plVar18 = local_1b0;
              if (local_1b0 != (longlong *)0x0) {
                LOCK();
                plVar7 = local_1b0 + 1;
                *(int *)plVar7 = (int)*plVar7 + -1;
                UNLOCK();
                if ((int)*plVar7 == 0) {
                  (**(code **)*local_1b0)(local_1b0);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar18 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar18 + 8))(plVar18);
                  }
                }
              }
              FUN_180044970(local_1d8);
            }
            local_268 = local_248;
          }
          iVar14 = _Mtx_unlock(local_268);
          if (iVar14 != 0) {
            std::_Throw_C_error(iVar14);
          }
        }
        else {
          cVar12 = FUN_18001dbc0(4);
          if (cVar12 != '\0') {
            uVar16 = FUN_18001db50();
            local_288 = (longlong *)CONCAT44(local_288._4_4_,0x4af);
            FUN_180015b40(uVar16,4,"[%s@%d] Closing sol, cancel batch run module",
                          "CControlDelegate::BatchRunNodesSelf");
          }
          *(undefined1 *)(param_1 + 0x23) = 0;
          BVar13 = SetEvent(*(HANDLE *)(param_1 + 0x558));
          if (BVar13 == 0) {
            GetLastError();
          }
          lVar15 = 0xe000001d;
        }
        if (0xf < local_188) {
          operator_delete((void *)CONCAT71(uStack_19f,local_1a0));
        }
        local_188 = 0xf;
        local_190 = 0;
        local_1a0 = 0;
      }
      if (local_238 != (longlong *)0x0) {
        LOCK();
        plVar18 = local_238 + 1;
        *(int *)plVar18 = (int)*plVar18 + -1;
        UNLOCK();
        if ((int)*plVar18 == 0) {
          (**(code **)*local_238)(local_238);
          LOCK();
          piVar1 = (int *)((longlong)local_238 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_238 + 8))(local_238);
          }
        }
      }
      if (local_260 != (longlong *)0x0) {
        LOCK();
        plVar18 = local_260 + 1;
        *(int *)plVar18 = (int)*plVar18 + -1;
        UNLOCK();
        if ((int)*plVar18 == 0) {
          (**(code **)*local_260)(local_260);
          LOCK();
          piVar1 = (int *)((longlong)local_260 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_260 + 8))(local_260);
          }
        }
      }
      if (local_270 != (longlong *)0x0) {
        LOCK();
        plVar18 = local_270 + 1;
        *(int *)plVar18 = (int)*plVar18 + -1;
        UNLOCK();
        if ((int)*plVar18 == 0) {
          (**(code **)*local_270)(local_270);
          LOCK();
          piVar1 = (int *)((longlong)local_270 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_270 + 8))(local_270);
          }
        }
      }
    }
    else {
      *(undefined1 *)(param_1 + 0x23) = 0;
    }
  }
  else {
    lVar15 = 0xe0000300;
  }
  return lVar15;
}


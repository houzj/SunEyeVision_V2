
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18009c8c0(longlong param_1,int *param_2,int param_3,int *param_4,longlong *param_5)

{
  undefined8 *puVar1;
  bool bVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  longlong lVar7;
  int *piVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 **ppuVar11;
  int *piVar12;
  undefined8 *puVar13;
  undefined8 uVar14;
  longlong *plVar15;
  int *_DstBuf;
  longlong *plVar16;
  longlong *plVar17;
  int iVar18;
  longlong *plVar19;
  longlong *plVar20;
  undefined1 auStack_318 [32];
  undefined4 local_2f8;
  int local_2f0;
  int local_2e8;
  longlong local_2e0;
  undefined8 *local_2d8;
  int *local_2d0;
  int local_2c8;
  int *local_2c0;
  int local_2b8;
  longlong *local_2b0;
  int *local_2a8;
  int *local_2a0;
  undefined8 *local_298;
  longlong *local_290;
  longlong *local_288;
  undefined8 *local_280;
  longlong local_278;
  undefined8 local_270;
  longlong local_268;
  undefined1 local_260;
  undefined7 uStack_25f;
  undefined8 local_250;
  ulonglong local_248;
  void *local_240 [3];
  ulonglong local_228;
  undefined1 local_218 [464];
  ulonglong local_48;
  
  local_270 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_318;
  local_278 = param_1;
  local_268 = param_1;
  iVar6 = _Mtx_lock();
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  iVar6 = FUN_18009c760(param_1,param_5);
  if (param_3 < iVar6) {
    *param_4 = iVar6;
    uVar14 = 0xe0000012;
  }
  else if (param_2 == (int *)0x0) {
    uVar14 = 0xe0000001;
  }
  else {
    iVar18 = 0;
    local_2b8 = 0;
    *param_2 = iVar6;
    local_2a0 = param_2 + 1;
    *local_2a0 = 0;
    param_2 = param_2 + 2;
    plVar17 = *(longlong **)(param_1 + 8);
    local_288 = plVar17;
    plVar19 = (longlong *)*plVar17;
    iVar6 = 0;
    if (plVar19 != plVar17) {
      do {
        iVar18 = iVar6;
        puVar1 = (undefined8 *)*param_5;
        puVar13 = puVar1;
        if (*(char *)((longlong)puVar1[1] + 0x19) == '\0') {
          puVar9 = (undefined8 *)puVar1[1];
          do {
            if (*(int *)((longlong)puVar9 + 0x1c) < (int)plVar19[4]) {
              puVar10 = (undefined8 *)puVar9[2];
            }
            else {
              puVar10 = (undefined8 *)*puVar9;
              puVar13 = puVar9;
            }
            puVar9 = puVar10;
          } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
        }
        if ((puVar13 == puVar1) || ((int)plVar19[4] < *(int *)((longlong)puVar13 + 0x1c))) {
          local_298 = puVar1;
          ppuVar11 = &local_298;
        }
        else {
          local_280 = puVar13;
          ppuVar11 = &local_280;
        }
        if (*ppuVar11 != puVar1) {
          *local_2a0 = *local_2a0 + 1;
          *param_2 = (int)plVar19[4];
          local_2a8 = param_2 + 1;
          param_2[1] = 0;
          local_2c0 = param_2 + 2;
          local_2c8 = 0;
          plVar20 = (longlong *)plVar19[5];
          plVar15 = (longlong *)*plVar20;
          local_2b0 = plVar15;
          local_290 = plVar20;
          if (plVar15 != plVar20) {
            do {
              puVar1 = *(undefined8 **)plVar15[9];
              plVar16 = plVar15;
              _DstBuf = local_2c0;
              plVar17 = local_288;
              for (puVar13 = (undefined8 *)*puVar1; local_288 = plVar17, puVar13 != puVar1;
                  puVar13 = (undefined8 *)*puVar13) {
                *local_2a8 = *local_2a8 + 1;
                sprintf_s((char *)_DstBuf,0x80,"%s");
                _DstBuf[0x20] = (int)plVar15[8];
                _DstBuf[0x21] = *(int *)puVar13[2];
                lVar7 = 2;
                piVar8 = _DstBuf + 0x22;
                puVar9 = (undefined8 *)(puVar13[2] + 4);
                do {
                  puVar10 = puVar9;
                  piVar12 = piVar8;
                  uVar14 = puVar10[1];
                  *(undefined8 *)piVar12 = *puVar10;
                  *(undefined8 *)(piVar12 + 2) = uVar14;
                  uVar14 = puVar10[3];
                  *(undefined8 *)(piVar12 + 4) = puVar10[2];
                  *(undefined8 *)(piVar12 + 6) = uVar14;
                  uVar14 = puVar10[5];
                  *(undefined8 *)(piVar12 + 8) = puVar10[4];
                  *(undefined8 *)(piVar12 + 10) = uVar14;
                  uVar14 = puVar10[7];
                  *(undefined8 *)(piVar12 + 0xc) = puVar10[6];
                  *(undefined8 *)(piVar12 + 0xe) = uVar14;
                  uVar14 = puVar10[9];
                  *(undefined8 *)(piVar12 + 0x10) = puVar10[8];
                  *(undefined8 *)(piVar12 + 0x12) = uVar14;
                  uVar14 = puVar10[0xb];
                  *(undefined8 *)(piVar12 + 0x14) = puVar10[10];
                  *(undefined8 *)(piVar12 + 0x16) = uVar14;
                  iVar6 = *(int *)((longlong)puVar10 + 100);
                  iVar18 = *(int *)(puVar10 + 0xd);
                  iVar3 = *(int *)((longlong)puVar10 + 0x6c);
                  piVar12[0x18] = *(int *)(puVar10 + 0xc);
                  piVar12[0x19] = iVar6;
                  piVar12[0x1a] = iVar18;
                  piVar12[0x1b] = iVar3;
                  piVar8 = piVar12 + 0x20;
                  iVar6 = *(int *)((longlong)puVar10 + 0x74);
                  iVar18 = *(int *)(puVar10 + 0xf);
                  iVar3 = *(int *)((longlong)puVar10 + 0x7c);
                  piVar12[0x1c] = *(int *)(puVar10 + 0xe);
                  piVar12[0x1d] = iVar6;
                  piVar12[0x1e] = iVar18;
                  piVar12[0x1f] = iVar3;
                  lVar7 = lVar7 + -1;
                  puVar9 = puVar10 + 0x10;
                } while (lVar7 != 0);
                *(undefined8 *)piVar8 = puVar10[0x10];
                piVar12[0x22] = *(int *)(puVar10 + 0x11);
                _DstBuf = _DstBuf + 0x65;
                FUN_18007d820(piVar8,puVar13[2],local_218);
                if ((DAT_1802b2218 & 1) == 0) {
                  DAT_1802b2218 = DAT_1802b2218 | 1;
                  _DAT_1802b2230 = 1;
                  DAT_1802b2238 = 0;
                  DAT_1802b2240 = (longlong *)0x0;
                  uRam00000001802b2248 = 0;
                  DAT_1802b2250 = 0;
                  uRam00000001802b2258 = 0;
                  DAT_1802b2260 = 0;
                  uRam00000001802b2268 = 0;
                  _DAT_1802b2270 = 0;
                  atexit(thunk_FUN_18001da80);
                }
                plVar17 = DAT_1802b2240;
                lVar7 = DAT_1802b2238;
                if (DAT_1802b2240 != (longlong *)0x0) {
                  LOCK();
                  *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                  UNLOCK();
                }
                if (lVar7 == 0) {
                  if (plVar17 != (longlong *)0x0) {
                    LOCK();
                    plVar20 = plVar17 + 1;
                    *(int *)plVar20 = (int)*plVar20 + -1;
                    UNLOCK();
                    if ((int)*plVar20 == 0) {
                      (**(code **)*plVar17)(plVar17);
                      LOCK();
                      piVar8 = (int *)((longlong)plVar17 + 0xc);
                      *piVar8 = *piVar8 + -1;
                      UNLOCK();
                      if (*piVar8 == 0) {
                        (**(code **)(*plVar17 + 8))(plVar17);
                      }
                    }
                  }
                  bVar2 = false;
                }
                else {
                  bVar2 = *(int *)(lVar7 + 0x40) < 3;
                  if (plVar17 != (longlong *)0x0) {
                    LOCK();
                    plVar20 = plVar17 + 1;
                    *(int *)plVar20 = (int)*plVar20 + -1;
                    UNLOCK();
                    if ((int)*plVar20 == 0) {
                      (**(code **)*plVar17)(plVar17);
                      LOCK();
                      piVar8 = (int *)((longlong)plVar17 + 0xc);
                      *piVar8 = *piVar8 + -1;
                      UNLOCK();
                      if (*piVar8 == 0) {
                        (**(code **)(*plVar17 + 8))(plVar17);
                      }
                    }
                  }
                }
                if (bVar2) {
                  piVar8 = (int *)FUN_180107500(local_240,local_218);
                  local_2c0 = piVar8;
                  puVar9 = (undefined8 *)FUN_180107710(&local_260,(int)plVar15[8]);
                  if (0xf < *(ulonglong *)(piVar8 + 6)) {
                    local_2c0 = *(int **)piVar8;
                  }
                  if (0xf < (ulonglong)puVar9[3]) {
                    puVar9 = (undefined8 *)*puVar9;
                  }
                  plVar17 = plVar15 + 4;
                  if (0xf < (ulonglong)plVar15[7]) {
                    plVar17 = (longlong *)plVar15[4];
                  }
                  if ((DAT_1802b2218 & 1) == 0) {
                    DAT_1802b2218 = DAT_1802b2218 | 1;
                    _DAT_1802b2230 = 1;
                    DAT_1802b2238 = 0;
                    DAT_1802b2240 = (longlong *)0x0;
                    uRam00000001802b2248 = 0;
                    DAT_1802b2250 = 0;
                    uRam00000001802b2258 = 0;
                    DAT_1802b2260 = 0;
                    uRam00000001802b2268 = 0;
                    _DAT_1802b2270 = 0;
                    atexit(thunk_FUN_18001da80);
                  }
                  local_2d0 = local_2c0;
                  local_2e8 = local_2c8;
                  local_2f0 = (int)plVar19[4];
                  local_2f8 = 0x1bf;
                  local_2e0 = (longlong)plVar17;
                  local_2d8 = puVar9;
                  FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [Module %d][%d] var name=%s, type=%s,\n%s"
                                ,"CGlobalVarBindingMgr::WriteBindingInfoToMem");
                  if (0xf < local_248) {
                    operator_delete((void *)CONCAT71(uStack_25f,local_260));
                  }
                  local_248 = 0xf;
                  local_250 = 0;
                  local_260 = 0;
                  if (0xf < local_228) {
                    operator_delete(local_240[0]);
                  }
                }
                local_2c8 = local_2c8 + 1;
                iVar18 = local_2b8 + 1;
                plVar16 = local_2b0;
                plVar20 = local_290;
                local_2b8 = iVar18;
                plVar17 = local_288;
              }
              if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
                plVar15 = (longlong *)plVar16[2];
                if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
                  cVar5 = *(char *)(*plVar15 + 0x19);
                  plVar16 = plVar15;
                  plVar15 = (longlong *)*plVar15;
                  while (local_2b0 = plVar16, cVar5 == '\0') {
                    cVar5 = *(char *)(*plVar15 + 0x19);
                    plVar16 = plVar15;
                    plVar15 = (longlong *)*plVar15;
                  }
                }
                else {
                  cVar5 = *(char *)(plVar16[1] + 0x19);
                  plVar4 = (longlong *)plVar16[1];
                  plVar15 = plVar16;
                  while ((plVar16 = plVar4, local_2b0 = plVar16, cVar5 == '\0' &&
                         (plVar15 == (longlong *)plVar16[2]))) {
                    cVar5 = *(char *)(plVar16[1] + 0x19);
                    plVar4 = (longlong *)plVar16[1];
                    plVar15 = plVar16;
                  }
                }
              }
              plVar15 = plVar16;
              local_2c0 = _DstBuf;
            } while (plVar16 != plVar20);
          }
          param_2 = local_2c0;
          cVar5 = FUN_18001dbc0(2);
          if (cVar5 != '\0') {
            lVar7 = plVar19[6];
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = (longlong *)0x0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            local_2e8 = (int)lVar7;
            local_2f0 = (int)plVar19[4];
            local_2f8 = 0x1c6;
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [Module %d] saved %d binding variable(s)",
                          "CGlobalVarBindingMgr::WriteBindingInfoToMem");
          }
        }
        if (*(char *)((longlong)plVar19 + 0x19) == '\0') {
          plVar20 = (longlong *)plVar19[2];
          if (*(char *)((longlong)plVar20 + 0x19) == '\0') {
            cVar5 = *(char *)(*plVar20 + 0x19);
            plVar19 = plVar20;
            plVar20 = (longlong *)*plVar20;
            while (cVar5 == '\0') {
              cVar5 = *(char *)(*plVar20 + 0x19);
              plVar19 = plVar20;
              plVar20 = (longlong *)*plVar20;
            }
          }
          else {
            cVar5 = *(char *)(plVar19[1] + 0x19);
            plVar15 = (longlong *)plVar19[1];
            plVar20 = plVar19;
            while ((plVar19 = plVar15, cVar5 == '\0' && (plVar20 == (longlong *)plVar19[2]))) {
              cVar5 = *(char *)(plVar19[1] + 0x19);
              plVar15 = (longlong *)plVar19[1];
              plVar20 = plVar19;
            }
          }
        }
        param_1 = local_278;
        iVar6 = iVar18;
      } while (plVar19 != plVar17);
    }
    cVar5 = FUN_18001dbc0(2);
    if (cVar5 != '\0') {
      uVar14 = FUN_18001db50();
      local_2f8 = 0x1c9;
      local_2f0 = iVar18;
      FUN_180015b40(uVar14,2,"[%s@%d] there contains %d module\'s binding info",
                    "CGlobalVarBindingMgr::WriteBindingInfoToMem");
    }
    uVar14 = 0;
  }
  iVar6 = _Mtx_unlock(param_1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  return uVar14;
}


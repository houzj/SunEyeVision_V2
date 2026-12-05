
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4
FUN_180056090(undefined8 param_1,undefined8 param_2,u_long *param_3,u_long *param_4,
             undefined8 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  u_long uVar5;
  u_long uVar6;
  longlong *plVar7;
  char cVar8;
  u_long uVar9;
  int iVar10;
  wchar_t *_Filename;
  FILE *pFVar11;
  u_long *puVar12;
  u_long *puVar13;
  u_long *puVar14;
  undefined8 uVar15;
  void *_DstBuf;
  u_long *puVar16;
  longlong lVar17;
  undefined8 *puVar18;
  int iVar19;
  undefined1 auStack_128 [32];
  undefined4 local_108;
  undefined8 *local_100;
  undefined8 *local_f8;
  u_long *local_f0;
  u_long *local_e8;
  u_long local_d8;
  u_long local_d4;
  u_long *local_d0;
  undefined8 *local_c8;
  undefined4 local_c0;
  u_long local_bc;
  u_long local_b8;
  u_long local_b4;
  FILE *local_b0;
  u_long *local_a8;
  u_long *local_a0;
  u_long *local_98;
  u_long *local_90;
  undefined2 local_88 [8];
  undefined8 local_78;
  undefined8 local_70;
  undefined8 local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  local_c8 = param_5;
  iVar19 = 0;
  local_c0 = 0;
  local_a0 = param_3;
  local_90 = param_3;
  _Filename = (wchar_t *)FUN_18003ee00(param_2);
  pFVar11 = _wfopen(_Filename,L"rb");
  local_b0 = pFVar11;
  if (pFVar11 == (FILE *)0x0) {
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
    plVar7 = DAT_1802b2240;
    lVar17 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar17 == 0) {
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar7 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
          }
        }
      }
    }
    else {
      iVar19 = *(int *)(lVar17 + 0x40);
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar7 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
          }
        }
      }
      if (iVar19 < 3) {
        local_70 = 7;
        local_78 = 0;
        local_88[0] = 0;
        FUN_18003efa0(local_88,param_2,0,0xffffffffffffffff);
        local_f8 = (undefined8 *)FUN_1800dabb0(local_60,local_88,1);
        if (0xf < (ulonglong)local_f8[3]) {
          local_f8 = (undefined8 *)*local_f8;
        }
        puVar18 = local_c8;
        if (0xf < (ulonglong)local_c8[3]) {
          puVar18 = (undefined8 *)*local_c8;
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
        local_108 = 0x1018;
        local_100 = puVar18;
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Open file error, file path=%s",
                      "CControlDelegate::ReadFromSPFormat");
        if (0xf < local_48) {
          operator_delete(local_60[0]);
        }
      }
    }
    local_c0 = 0xe0000201;
  }
  else {
    local_b8 = 0;
    fread(&local_b8,1,4,pFVar11);
    uVar9 = ntohl(local_b8);
    *param_4 = uVar9;
    local_d8 = 0;
    fread(&local_d8,1,4,pFVar11);
    local_d8 = ntohl(local_d8);
    *param_3 = local_d8;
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
    plVar7 = DAT_1802b2240;
    lVar17 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar17 == 0) {
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar7 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
          }
        }
      }
    }
    else {
      iVar10 = *(int *)(lVar17 + 0x40);
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar7 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
          }
        }
      }
      if (iVar10 < 2) {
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
        local_100 = (undefined8 *)FUN_180006450(local_c8);
        local_f8 = (undefined8 *)CONCAT44(local_f8._4_4_,local_d8);
        local_108 = 0x102b;
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Totally parameter count: %d",
                      "CControlDelegate::ReadFromSPFormat");
      }
    }
    local_98 = (u_long *)0x0;
    if (local_d8 - 1 < 0xff) {
      iVar10 = local_d8 * 0x504;
      local_d0 = (u_long *)CONCAT44(local_d0._4_4_,iVar10);
      puVar12 = operator_new((longlong)iVar10);
      local_a8 = puVar12;
      local_98 = puVar12;
      fread(puVar12,1,(longlong)iVar10,pFVar11);
      if (puVar12 != (u_long *)0x0) {
        puVar13 = puVar12;
        if (0 < (int)local_d8) {
          local_d0 = param_3 + 1;
          iVar10 = iVar19;
          do {
            puVar13 = local_a8;
            if (0xff < iVar10) break;
            lVar17 = 2;
            puVar13 = puVar12;
            puVar16 = local_d0;
            do {
              uVar15 = *(undefined8 *)(puVar13 + 2);
              *(undefined8 *)puVar16 = *(undefined8 *)puVar13;
              *(undefined8 *)(puVar16 + 2) = uVar15;
              uVar15 = *(undefined8 *)(puVar13 + 6);
              *(undefined8 *)(puVar16 + 4) = *(undefined8 *)(puVar13 + 4);
              *(undefined8 *)(puVar16 + 6) = uVar15;
              uVar15 = *(undefined8 *)(puVar13 + 10);
              *(undefined8 *)(puVar16 + 8) = *(undefined8 *)(puVar13 + 8);
              *(undefined8 *)(puVar16 + 10) = uVar15;
              uVar15 = *(undefined8 *)(puVar13 + 0xe);
              *(undefined8 *)(puVar16 + 0xc) = *(undefined8 *)(puVar13 + 0xc);
              *(undefined8 *)(puVar16 + 0xe) = uVar15;
              uVar15 = *(undefined8 *)(puVar13 + 0x12);
              *(undefined8 *)(puVar16 + 0x10) = *(undefined8 *)(puVar13 + 0x10);
              *(undefined8 *)(puVar16 + 0x12) = uVar15;
              uVar15 = *(undefined8 *)(puVar13 + 0x16);
              *(undefined8 *)(puVar16 + 0x14) = *(undefined8 *)(puVar13 + 0x14);
              *(undefined8 *)(puVar16 + 0x16) = uVar15;
              uVar15 = *(undefined8 *)(puVar13 + 0x1a);
              *(undefined8 *)(puVar16 + 0x18) = *(undefined8 *)(puVar13 + 0x18);
              *(undefined8 *)(puVar16 + 0x1a) = uVar15;
              puVar14 = puVar16 + 0x20;
              uVar15 = *(undefined8 *)(puVar13 + 0x1e);
              *(undefined8 *)(puVar16 + 0x1c) = *(undefined8 *)(puVar13 + 0x1c);
              *(undefined8 *)(puVar16 + 0x1e) = uVar15;
              puVar13 = puVar13 + 0x20;
              lVar17 = lVar17 + -1;
              puVar16 = puVar14;
            } while (lVar17 != 0);
            *puVar14 = *puVar13;
            puVar13 = local_d0 + 0x41;
            puVar16 = puVar12 + 0x41;
            lVar17 = 8;
            puVar14 = puVar13;
            do {
              uVar15 = *(undefined8 *)(puVar16 + 2);
              *(undefined8 *)puVar14 = *(undefined8 *)puVar16;
              *(undefined8 *)(puVar14 + 2) = uVar15;
              uVar15 = *(undefined8 *)(puVar16 + 6);
              *(undefined8 *)(puVar14 + 4) = *(undefined8 *)(puVar16 + 4);
              *(undefined8 *)(puVar14 + 6) = uVar15;
              uVar15 = *(undefined8 *)(puVar16 + 10);
              *(undefined8 *)(puVar14 + 8) = *(undefined8 *)(puVar16 + 8);
              *(undefined8 *)(puVar14 + 10) = uVar15;
              uVar15 = *(undefined8 *)(puVar16 + 0xe);
              *(undefined8 *)(puVar14 + 0xc) = *(undefined8 *)(puVar16 + 0xc);
              *(undefined8 *)(puVar14 + 0xe) = uVar15;
              uVar15 = *(undefined8 *)(puVar16 + 0x12);
              *(undefined8 *)(puVar14 + 0x10) = *(undefined8 *)(puVar16 + 0x10);
              *(undefined8 *)(puVar14 + 0x12) = uVar15;
              uVar15 = *(undefined8 *)(puVar16 + 0x16);
              *(undefined8 *)(puVar14 + 0x14) = *(undefined8 *)(puVar16 + 0x14);
              *(undefined8 *)(puVar14 + 0x16) = uVar15;
              uVar9 = puVar16[0x19];
              uVar5 = puVar16[0x1a];
              uVar6 = puVar16[0x1b];
              puVar14[0x18] = puVar16[0x18];
              puVar14[0x19] = uVar9;
              puVar14[0x1a] = uVar5;
              puVar14[0x1b] = uVar6;
              uVar9 = puVar16[0x1d];
              uVar5 = puVar16[0x1e];
              uVar6 = puVar16[0x1f];
              puVar14[0x1c] = puVar16[0x1c];
              puVar14[0x1d] = uVar9;
              puVar14[0x1e] = uVar5;
              puVar14[0x1f] = uVar6;
              puVar16 = puVar16 + 0x20;
              lVar17 = lVar17 + -1;
              puVar14 = puVar14 + 0x20;
            } while (lVar17 != 0);
            puVar12 = puVar12 + 0x141;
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
            plVar7 = DAT_1802b2240;
            lVar17 = DAT_1802b2238;
            if (DAT_1802b2240 != (longlong *)0x0) {
              LOCK();
              *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
              UNLOCK();
            }
            if (lVar17 == 0) {
              if (plVar7 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar7 + 1;
                lVar17 = *plVar1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)lVar17 == 1) {
                  (**(code **)*plVar7)(plVar7);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar7 + 0xc);
                  iVar3 = *piVar2;
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (iVar3 == 1) {
                    (**(code **)(*plVar7 + 8))(plVar7);
                  }
                }
              }
            }
            else {
              iVar3 = *(int *)(lVar17 + 0x40);
              if (plVar7 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar7 + 1;
                lVar17 = *plVar1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)lVar17 == 1) {
                  (**(code **)*plVar7)(plVar7);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar7 + 0xc);
                  iVar4 = *piVar2;
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (iVar4 == 1) {
                    (**(code **)(*plVar7 + 8))(plVar7);
                  }
                }
              }
              if (iVar3 < 2) {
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
                local_100 = (undefined8 *)FUN_180006450(local_c8);
                local_f0 = local_d0;
                local_f8 = (undefined8 *)CONCAT44(local_f8._4_4_,iVar10);
                local_108 = 0x1052;
                local_e8 = puVar13;
                FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Read key->value[%d]: %s --> %s",
                              "CControlDelegate::ReadFromSPFormat");
              }
            }
            iVar10 = iVar10 + 1;
            local_d0 = local_d0 + 0x161;
            puVar13 = local_a8;
          } while (iVar10 < (int)local_d8);
        }
        operator_delete__(puVar13);
      }
    }
    else if ((local_d8 != 0) && (cVar8 = FUN_18001dbc0(4), cVar8 != '\0')) {
      uVar15 = FUN_18001db50();
      local_100 = (undefined8 *)CONCAT44(local_100._4_4_,local_d8);
      local_108 = 0x1040;
      FUN_180015b40(uVar15,4,"[%s@%d] Parameter number is out of range, number=%d",
                    "CControlDelegate::ReadFromSPFormat");
    }
    pFVar11 = local_b0;
    local_bc = 0;
    fread(&local_bc,1,4,local_b0);
    uVar9 = ntohl(local_bc);
    puVar12 = local_a0;
    local_a0[0x16122] = uVar9;
    if (uVar9 == 1) {
      local_b4 = 0;
      fread(&local_b4,1,4,pFVar11);
      uVar9 = ntohl(local_b4);
      puVar12[0x16124] = uVar9;
      for (; (iVar19 < (int)uVar9 && (iVar19 < 0x80)); iVar19 = iVar19 + 1) {
        puVar12 = puVar12 + (longlong)iVar19 * 0x46 + 0x16126;
        fread(puVar12,1,0x104,pFVar11);
        local_d4 = 0;
        fread(&local_d4,1,4,pFVar11);
        local_d4 = ntohl(local_d4);
        puVar12[0x44] = local_d4;
        _DstBuf = operator_new((longlong)(int)local_d4);
        *(void **)(puVar12 + 0x42) = _DstBuf;
        fread(_DstBuf,1,(longlong)(int)local_d4,pFVar11);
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
        plVar7 = DAT_1802b2240;
        lVar17 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar17 == 0) {
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            lVar17 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar17 == 1) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              iVar10 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar10 == 1) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
        }
        else {
          iVar10 = *(int *)(lVar17 + 0x40);
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            lVar17 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar17 == 1) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              iVar3 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
          pFVar11 = local_b0;
          if (iVar10 < 2) {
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
            local_100 = (undefined8 *)FUN_180006450(local_c8);
            local_e8 = (u_long *)CONCAT44(local_e8._4_4_,local_d4);
            local_f8 = (undefined8 *)CONCAT44(local_f8._4_4_,iVar19);
            local_108 = 0x1084;
            local_f0 = puVar12;
            FUN_180015b40(&DAT_1802b2230,1,
                          "[%s@%d] %s User custom data, index=%d, name=%s, length=%d",
                          "CControlDelegate::ReadFromSPFormat");
            pFVar11 = local_b0;
          }
        }
        puVar12 = local_a0;
      }
    }
    else {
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
      plVar7 = DAT_1802b2240;
      lVar17 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar17 == 0) {
        if (plVar7 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar7 + 1;
          lVar17 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar17 == 1) {
            (**(code **)*plVar7)(plVar7);
            LOCK();
            piVar2 = (int *)((longlong)plVar7 + 0xc);
            iVar19 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar19 == 1) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
      }
      else {
        iVar19 = *(int *)(lVar17 + 0x40);
        if (plVar7 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar7 + 1;
          lVar17 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar17 == 1) {
            (**(code **)*plVar7)(plVar7);
            LOCK();
            piVar2 = (int *)((longlong)plVar7 + 0xc);
            iVar10 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar10 == 1) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
        if (iVar19 < 2) {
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
          local_100 = (undefined8 *)FUN_180006450(local_c8);
          local_108 = 0x1089;
          FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s No user custom data",
                        "CControlDelegate::ReadFromSPFormat");
        }
      }
    }
    if (pFVar11 != (FILE *)0x0) {
      fclose(pFVar11);
    }
  }
  return local_c0;
}


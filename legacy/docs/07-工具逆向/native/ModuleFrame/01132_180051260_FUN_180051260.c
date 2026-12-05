
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180051260(undefined8 param_1,undefined8 *param_2,u_long *param_3,undefined8 *param_4,
                 longlong param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  u_long uVar7;
  u_long uVar8;
  char cVar9;
  uint uVar10;
  u_long uVar11;
  int iVar12;
  u_long uVar13;
  longlong lVar14;
  longlong *plVar15;
  undefined8 uVar16;
  u_long *puVar17;
  u_long *puVar18;
  u_long *puVar19;
  void *_Dst;
  undefined8 *_Buf1;
  u_long *puVar20;
  undefined8 *_Buf2;
  longlong lVar21;
  ulonglong _Size;
  int iVar22;
  u_long *puVar23;
  __uint64 _Size_00;
  undefined8 in_stack_ffffffffffffff78;
  undefined4 uVar24;
  u_long *in_stack_ffffffffffffff88;
  undefined4 uVar25;
  longlong local_68;
  longlong local_60;
  u_long *local_58;
  undefined8 local_50;
  u_long *local_48;
  longlong *local_40;
  
  local_50 = 0xfffffffffffffffe;
  iVar22 = 0;
  lVar14 = FUN_1800202d0(param_5 + 8);
  lVar21 = *(longlong *)(param_5 + 8);
  uVar10 = 0;
  if (lVar14 != lVar21) {
    _Buf2 = (undefined8 *)(lVar14 + 0x20);
    uVar5 = *(ulonglong *)(lVar14 + 0x30);
    if (0xf < *(ulonglong *)(lVar14 + 0x38)) {
      _Buf2 = (undefined8 *)*_Buf2;
    }
    uVar6 = param_2[2];
    _Buf1 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      _Buf1 = (undefined8 *)*param_2;
    }
    _Size = uVar5;
    if (uVar6 < uVar5) {
      _Size = uVar6;
    }
    if (_Size != 0) {
      uVar10 = memcmp(_Buf1,_Buf2,_Size);
    }
    if (uVar10 == 0) {
      if (uVar6 < uVar5) {
        uVar10 = 0xffffffff;
      }
      else {
        uVar10 = (uint)(uVar6 != uVar5);
      }
    }
    if (-1 < (int)uVar10) {
      local_68 = lVar14;
      plVar15 = &local_68;
      goto LAB_180051327;
    }
  }
  local_60 = lVar21;
  plVar15 = &local_60;
LAB_180051327:
  lVar14 = *plVar15;
  if (lVar14 == lVar21) {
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
    plVar15 = DAT_1802b2240;
    lVar21 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar21 == 0) {
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        lVar21 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar21 == 1) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          iVar22 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar22 == 1) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
    }
    else {
      iVar22 = *(int *)(lVar21 + 0x40);
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        lVar21 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar21 == 1) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          iVar12 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar12 == 1) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
      if (iVar22 < 5) {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        if (0xf < (ulonglong)param_4[3]) {
          param_4 = (undefined8 *)*param_4;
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
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] %s Open file error, file path=%s",
                      "CControlDelegate::ReadModuleDataFromCache",0xd8d,param_4,param_2);
      }
    }
    iVar22 = -0x1ffffdff;
  }
  else {
    plVar15 = *(longlong **)(lVar14 + 0x48);
    puVar23 = *(u_long **)(lVar14 + 0x40);
    if (plVar15 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar15 + 1) = (int)plVar15[1] + 1;
      UNLOCK();
    }
    local_48 = puVar23;
    local_40 = plVar15;
    if (puVar23 == (u_long *)0x0) {
      cVar9 = FUN_18001dbc0(4);
      if (cVar9 != '\0') {
        if (0xf < (ulonglong)param_4[3]) {
          param_4 = (undefined8 *)*param_4;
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
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] %s Data is empty",
                      "CControlDelegate::ReadModuleDataFromCache",0xd98,param_4);
      }
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        lVar21 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar21 == 1) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          iVar22 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar22 == 1) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
      iVar22 = -0x1fffffe8;
    }
    else {
      uVar11 = ntohl(*puVar23);
      puVar23 = puVar23 + 1;
      cVar9 = FUN_18001dbc0(1);
      uVar24 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
      if (cVar9 != '\0') {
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
        uVar16 = FUN_180006450(param_4);
        in_stack_ffffffffffffff78 = CONCAT44(uVar24,uVar11);
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Totally parameter count: %d",
                      "CControlDelegate::ReadModuleDataFromCache",0xda3,uVar16,
                      in_stack_ffffffffffffff78);
      }
      *param_3 = uVar11;
      param_5 = 0;
      local_58 = (u_long *)(longlong)(int)uVar11;
      if (0 < (int)uVar11) {
        puVar19 = param_3 + 1;
        iVar12 = iVar22;
        do {
          if (0xff < iVar12) break;
          lVar21 = 2;
          puVar17 = puVar23;
          puVar20 = puVar19;
          do {
            uVar16 = *(undefined8 *)(puVar17 + 2);
            *(undefined8 *)puVar20 = *(undefined8 *)puVar17;
            *(undefined8 *)(puVar20 + 2) = uVar16;
            uVar16 = *(undefined8 *)(puVar17 + 6);
            *(undefined8 *)(puVar20 + 4) = *(undefined8 *)(puVar17 + 4);
            *(undefined8 *)(puVar20 + 6) = uVar16;
            uVar16 = *(undefined8 *)(puVar17 + 10);
            *(undefined8 *)(puVar20 + 8) = *(undefined8 *)(puVar17 + 8);
            *(undefined8 *)(puVar20 + 10) = uVar16;
            uVar16 = *(undefined8 *)(puVar17 + 0xe);
            *(undefined8 *)(puVar20 + 0xc) = *(undefined8 *)(puVar17 + 0xc);
            *(undefined8 *)(puVar20 + 0xe) = uVar16;
            uVar16 = *(undefined8 *)(puVar17 + 0x12);
            *(undefined8 *)(puVar20 + 0x10) = *(undefined8 *)(puVar17 + 0x10);
            *(undefined8 *)(puVar20 + 0x12) = uVar16;
            uVar16 = *(undefined8 *)(puVar17 + 0x16);
            *(undefined8 *)(puVar20 + 0x14) = *(undefined8 *)(puVar17 + 0x14);
            *(undefined8 *)(puVar20 + 0x16) = uVar16;
            uVar16 = *(undefined8 *)(puVar17 + 0x1a);
            *(undefined8 *)(puVar20 + 0x18) = *(undefined8 *)(puVar17 + 0x18);
            *(undefined8 *)(puVar20 + 0x1a) = uVar16;
            puVar18 = puVar20 + 0x20;
            uVar16 = *(undefined8 *)(puVar17 + 0x1e);
            *(undefined8 *)(puVar20 + 0x1c) = *(undefined8 *)(puVar17 + 0x1c);
            *(undefined8 *)(puVar20 + 0x1e) = uVar16;
            puVar17 = puVar17 + 0x20;
            lVar21 = lVar21 + -1;
            puVar20 = puVar18;
          } while (lVar21 != 0);
          *puVar18 = *puVar17;
          puVar17 = puVar19 + 0x41;
          puVar20 = puVar23 + 0x41;
          lVar21 = 8;
          puVar18 = puVar17;
          do {
            uVar16 = *(undefined8 *)(puVar20 + 2);
            *(undefined8 *)puVar18 = *(undefined8 *)puVar20;
            *(undefined8 *)(puVar18 + 2) = uVar16;
            uVar16 = *(undefined8 *)(puVar20 + 6);
            *(undefined8 *)(puVar18 + 4) = *(undefined8 *)(puVar20 + 4);
            *(undefined8 *)(puVar18 + 6) = uVar16;
            uVar16 = *(undefined8 *)(puVar20 + 10);
            *(undefined8 *)(puVar18 + 8) = *(undefined8 *)(puVar20 + 8);
            *(undefined8 *)(puVar18 + 10) = uVar16;
            uVar16 = *(undefined8 *)(puVar20 + 0xe);
            *(undefined8 *)(puVar18 + 0xc) = *(undefined8 *)(puVar20 + 0xc);
            *(undefined8 *)(puVar18 + 0xe) = uVar16;
            uVar16 = *(undefined8 *)(puVar20 + 0x12);
            *(undefined8 *)(puVar18 + 0x10) = *(undefined8 *)(puVar20 + 0x10);
            *(undefined8 *)(puVar18 + 0x12) = uVar16;
            uVar16 = *(undefined8 *)(puVar20 + 0x16);
            *(undefined8 *)(puVar18 + 0x14) = *(undefined8 *)(puVar20 + 0x14);
            *(undefined8 *)(puVar18 + 0x16) = uVar16;
            uVar11 = puVar20[0x19];
            uVar13 = puVar20[0x1a];
            uVar7 = puVar20[0x1b];
            puVar18[0x18] = puVar20[0x18];
            puVar18[0x19] = uVar11;
            puVar18[0x1a] = uVar13;
            puVar18[0x1b] = uVar7;
            uVar16 = *(undefined8 *)(puVar20 + 0x1e);
            *(undefined8 *)(puVar18 + 0x1c) = *(undefined8 *)(puVar20 + 0x1c);
            *(undefined8 *)(puVar18 + 0x1e) = uVar16;
            puVar20 = puVar20 + 0x20;
            lVar21 = lVar21 + -1;
            puVar18 = puVar18 + 0x20;
          } while (lVar21 != 0);
          puVar23 = puVar23 + 0x141;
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
          plVar15 = DAT_1802b2240;
          lVar21 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar21 == 0) {
            if (plVar15 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar15 + 1;
              lVar21 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)lVar21 == 1) {
                (**(code **)*plVar15)(plVar15);
                LOCK();
                piVar2 = (int *)((longlong)plVar15 + 0xc);
                iVar3 = *piVar2;
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (iVar3 == 1) {
                  (**(code **)(*plVar15 + 8))(plVar15);
                }
              }
            }
          }
          else {
            iVar3 = *(int *)(lVar21 + 0x40);
            if (plVar15 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar15 + 1;
              lVar21 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)lVar21 == 1) {
                (**(code **)*plVar15)(plVar15);
                LOCK();
                piVar2 = (int *)((longlong)plVar15 + 0xc);
                iVar4 = *piVar2;
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (iVar4 == 1) {
                  (**(code **)(*plVar15 + 8))(plVar15);
                }
              }
            }
            uVar24 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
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
              uVar16 = FUN_180006450(param_4);
              in_stack_ffffffffffffff78 = CONCAT44(uVar24,iVar12);
              FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Read key->value[%d]: %s --> %s",
                            "CControlDelegate::ReadModuleDataFromCache",0xdb2,uVar16,
                            in_stack_ffffffffffffff78,puVar19,puVar17);
              in_stack_ffffffffffffff88 = puVar17;
            }
          }
          iVar12 = iVar12 + 1;
          param_5 = param_5 + 1;
          puVar19 = puVar19 + 0x161;
        } while (param_5 < (longlong)local_58);
      }
      uVar11 = ntohl(*puVar23);
      param_3[0x16122] = uVar11;
      if (uVar11 == 1) {
        uVar11 = ntohl(puVar23[1]);
        puVar23 = puVar23 + 2;
        param_3[0x16124] = uVar11;
        for (iVar12 = iVar22; (iVar12 < (int)uVar11 && (iVar12 < 0x80)); iVar12 = iVar12 + 1) {
          puVar20 = param_3 + (longlong)iVar12 * 0x46 + 0x16126;
          lVar21 = 2;
          puVar19 = puVar23;
          puVar17 = puVar20;
          do {
            uVar16 = *(undefined8 *)(puVar19 + 2);
            *(undefined8 *)puVar17 = *(undefined8 *)puVar19;
            *(undefined8 *)(puVar17 + 2) = uVar16;
            uVar16 = *(undefined8 *)(puVar19 + 6);
            *(undefined8 *)(puVar17 + 4) = *(undefined8 *)(puVar19 + 4);
            *(undefined8 *)(puVar17 + 6) = uVar16;
            uVar16 = *(undefined8 *)(puVar19 + 10);
            *(undefined8 *)(puVar17 + 8) = *(undefined8 *)(puVar19 + 8);
            *(undefined8 *)(puVar17 + 10) = uVar16;
            uVar16 = *(undefined8 *)(puVar19 + 0xe);
            *(undefined8 *)(puVar17 + 0xc) = *(undefined8 *)(puVar19 + 0xc);
            *(undefined8 *)(puVar17 + 0xe) = uVar16;
            uVar16 = *(undefined8 *)(puVar19 + 0x12);
            *(undefined8 *)(puVar17 + 0x10) = *(undefined8 *)(puVar19 + 0x10);
            *(undefined8 *)(puVar17 + 0x12) = uVar16;
            uVar16 = *(undefined8 *)(puVar19 + 0x16);
            *(undefined8 *)(puVar17 + 0x14) = *(undefined8 *)(puVar19 + 0x14);
            *(undefined8 *)(puVar17 + 0x16) = uVar16;
            uVar13 = puVar19[0x19];
            uVar7 = puVar19[0x1a];
            uVar8 = puVar19[0x1b];
            puVar17[0x18] = puVar19[0x18];
            puVar17[0x19] = uVar13;
            puVar17[0x1a] = uVar7;
            puVar17[0x1b] = uVar8;
            puVar18 = puVar17 + 0x20;
            uVar13 = puVar19[0x1d];
            uVar7 = puVar19[0x1e];
            uVar8 = puVar19[0x1f];
            puVar17[0x1c] = puVar19[0x1c];
            puVar17[0x1d] = uVar13;
            puVar17[0x1e] = uVar7;
            puVar17[0x1f] = uVar8;
            puVar19 = puVar19 + 0x20;
            lVar21 = lVar21 + -1;
            puVar17 = puVar18;
          } while (lVar21 != 0);
          *puVar18 = *puVar19;
          local_58 = puVar20;
          uVar13 = ntohl(puVar23[0x41]);
          _Size_00 = (__uint64)(int)uVar13;
          puVar20[0x44] = uVar13;
          _Dst = operator_new(_Size_00);
          *(void **)(puVar20 + 0x42) = _Dst;
          memcpy(_Dst,puVar23 + 0x42,_Size_00);
          puVar23 = (u_long *)((longlong)(puVar23 + 0x42) + _Size_00);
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
          plVar15 = DAT_1802b2240;
          lVar21 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar21 == 0) {
            if (plVar15 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar15 + 1;
              lVar21 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)lVar21 == 1) {
                (**(code **)*plVar15)(plVar15);
                LOCK();
                piVar2 = (int *)((longlong)plVar15 + 0xc);
                iVar3 = *piVar2;
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (iVar3 == 1) {
                  (**(code **)(*plVar15 + 8))(plVar15);
                }
              }
            }
          }
          else {
            iVar3 = *(int *)(lVar21 + 0x40);
            if (plVar15 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar15 + 1;
              lVar21 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)lVar21 == 1) {
                (**(code **)*plVar15)(plVar15);
                LOCK();
                piVar2 = (int *)((longlong)plVar15 + 0xc);
                iVar4 = *piVar2;
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (iVar4 == 1) {
                  (**(code **)(*plVar15 + 8))(plVar15);
                }
              }
            }
            uVar24 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
            uVar25 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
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
              uVar16 = FUN_180006450(param_4);
              in_stack_ffffffffffffff88 = (u_long *)CONCAT44(uVar25,uVar13);
              in_stack_ffffffffffffff78 = CONCAT44(uVar24,iVar12);
              FUN_180015b40(&DAT_1802b2230,1,
                            "[%s@%d] %s User custom data, index=%d, name=%s, length=%d",
                            "CControlDelegate::ReadModuleDataFromCache",0xde1,uVar16,
                            in_stack_ffffffffffffff78,local_58,in_stack_ffffffffffffff88);
            }
          }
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
        plVar15 = DAT_1802b2240;
        lVar21 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar21 == 0) {
          if (plVar15 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar15 + 1;
            lVar21 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar21 == 1) {
              (**(code **)*plVar15)(plVar15);
              LOCK();
              piVar2 = (int *)((longlong)plVar15 + 0xc);
              iVar12 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar12 == 1) {
                (**(code **)(*plVar15 + 8))(plVar15);
              }
            }
          }
        }
        else {
          iVar12 = *(int *)(lVar21 + 0x40);
          if (plVar15 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar15 + 1;
            lVar21 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar21 == 1) {
              (**(code **)*plVar15)(plVar15);
              LOCK();
              piVar2 = (int *)((longlong)plVar15 + 0xc);
              iVar3 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar15 + 8))(plVar15);
              }
            }
          }
          if (iVar12 < 2) {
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
            uVar16 = FUN_180006450(param_4);
            FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s No user custom data",
                          "CControlDelegate::ReadModuleDataFromCache",0xde6,uVar16);
          }
        }
      }
      plVar15 = local_40;
      if (local_40 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_40 + 1;
        lVar21 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar21 == 1) {
          (**(code **)*local_40)(local_40);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          iVar12 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar12 == 1) {
            (**(code **)(*local_40 + 8))();
          }
        }
      }
    }
  }
  return iVar22;
}


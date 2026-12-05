
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180056cc0(undefined8 param_1,undefined8 param_2,int *param_3,undefined8 *param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  wchar_t *_Filename;
  FILE *_File;
  int *piVar6;
  void *_DstBuf;
  longlong lVar7;
  int iVar8;
  int iVar9;
  int *piVar10;
  undefined1 auStack_108 [32];
  int *local_e8;
  undefined8 *local_e0;
  undefined8 *local_d8;
  int *local_d0;
  int *local_c8;
  undefined8 *local_b8;
  int *local_b0;
  FILE *local_a8;
  undefined8 *local_a0;
  int *local_98;
  undefined2 local_90 [8];
  undefined8 local_80;
  undefined8 local_78;
  undefined8 local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_70 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  if (param_3 == (int *)0x0) {
    iVar9 = -0x1fffffff;
  }
  else {
    iVar9 = 0;
    local_b0 = (int *)0x0;
    local_b8 = param_4;
    local_a0 = param_4;
    _Filename = (wchar_t *)FUN_18003ee00(param_2);
    _File = _wfopen(_Filename,L"rb");
    local_a8 = _File;
    if (_File == (FILE *)0x0) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        local_78 = 7;
        local_80 = 0;
        local_90[0] = 0;
        FUN_18003efa0(local_90,param_2,0,0xffffffffffffffff);
        local_d8 = (undefined8 *)FUN_1800dabb0(local_68,local_90,1);
        if (0xf < (ulonglong)local_d8[3]) {
          local_d8 = (undefined8 *)*local_d8;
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
        local_e8 = (int *)CONCAT44(local_e8._4_4_,0x10a8);
        local_e0 = param_4;
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] %s Open file error, file path=%s",
                      "CControlDelegate::ReadFromMPFormat");
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
      iVar9 = -0x1ffffdff;
    }
    else {
      piVar6 = operator_new(0x34708);
      local_b0 = piVar6;
      local_98 = piVar6;
      memset(piVar6,0,0x34708);
      fread(piVar6,1,0x34708,_File);
      cVar5 = FUN_18001dbc0(1);
      if (cVar5 != '\0') {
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
        local_e0 = (undefined8 *)FUN_180006450(param_4);
        local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,*piVar6);
        local_e8 = (int *)CONCAT44(local_e8._4_4_,0x10bd);
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Totally parameter count: %d",
                      "CControlDelegate::ReadFromMPFormat");
      }
      iVar8 = iVar9;
      if (0 < *piVar6) {
        do {
          if (0xff < iVar8) break;
          lVar7 = (longlong)iVar8;
          piVar10 = param_3 + lVar7 * 0x161 + 1;
          local_e8 = piVar6 + lVar7 * 0x86 + 1;
          _snprintf_s((char *)piVar10,0x104,0xffffffffffffffff,"%s");
          local_e8 = piVar6 + lVar7 * 0x86 + 0x42;
          _snprintf_s((char *)(piVar10 + 0x41),0x400,0xffffffffffffffff,"%s");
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
          plVar4 = DAT_1802b2240;
          lVar7 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar7 == 0) {
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar6 = (int *)((longlong)plVar4 + 0xc);
                *piVar6 = *piVar6 + -1;
                UNLOCK();
                if (*piVar6 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
          }
          else {
            iVar3 = *(int *)(lVar7 + 0x40);
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar6 = (int *)((longlong)plVar4 + 0xc);
                *piVar6 = *piVar6 + -1;
                UNLOCK();
                if (*piVar6 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
            param_4 = local_b8;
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
              param_4 = local_b8;
              local_e0 = (undefined8 *)FUN_180006450(local_b8);
              local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,iVar8);
              local_e8 = (int *)CONCAT44(local_e8._4_4_,0x10c7);
              local_d0 = piVar10;
              local_c8 = piVar10 + 0x41;
              FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Read key->value[%d]: %s --> %s",
                            "CControlDelegate::ReadFromMPFormat");
            }
          }
          *param_3 = *param_3 + 1;
          iVar8 = iVar8 + 1;
          piVar6 = local_98;
        } while (iVar8 < *local_98);
      }
      if (piVar6[0x881d] != 0) {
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
        plVar4 = DAT_1802b2240;
        lVar7 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar7 == 0) {
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar4 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar10 = (int *)((longlong)plVar4 + 0xc);
              *piVar10 = *piVar10 + -1;
              UNLOCK();
              if (*piVar10 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
        }
        else {
          iVar8 = *(int *)(lVar7 + 0x40);
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar4 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar10 = (int *)((longlong)plVar4 + 0xc);
              *piVar10 = *piVar10 + -1;
              UNLOCK();
              if (*piVar10 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
          if (iVar8 < 2) {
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
            local_e0 = (undefined8 *)FUN_180006450(param_4);
            local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,piVar6[0x881d]);
            local_e8 = (int *)CONCAT44(local_e8._4_4_,0x10d0);
            FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Totally user data count: %d",
                          "CControlDelegate::ReadFromMPFormat");
          }
        }
        param_3[0x16122] = 1;
        for (iVar8 = iVar9; (iVar8 < piVar6[0x881d] && (iVar8 < 0x80)); iVar8 = iVar8 + 1) {
          lVar7 = (longlong)iVar8;
          piVar10 = param_3 + lVar7 * 0x46 + 0x16126;
          iVar3 = piVar6[lVar7 * 0x48 + 0x8861];
          piVar10[0x44] = iVar3;
          _DstBuf = operator_new((longlong)iVar3);
          *(void **)(piVar10 + 0x42) = _DstBuf;
          fread(_DstBuf,1,(longlong)piVar10[0x44],local_a8);
          local_e8 = piVar6 + lVar7 * 0x48 + 0x881e;
          _snprintf_s((char *)piVar10,0x104,0xffffffffffffffff,"%s");
          param_3[0x16124] = param_3[0x16124] + 1;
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
          plVar4 = DAT_1802b2240;
          lVar7 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar7 == 0) {
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar10 = (int *)((longlong)plVar4 + 0xc);
                *piVar10 = *piVar10 + -1;
                UNLOCK();
                if (*piVar10 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
          }
          else {
            iVar3 = *(int *)(lVar7 + 0x40);
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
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
              local_e0 = (undefined8 *)FUN_180006450(local_b8);
              local_c8 = (int *)CONCAT44(local_c8._4_4_,piVar10[0x44]);
              local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,iVar8);
              local_e8 = (int *)CONCAT44(local_e8._4_4_,0x10e5);
              local_d0 = piVar10;
              FUN_180015b40(&DAT_1802b2230,1,
                            "[%s@%d] %s User custom data, index=%d, name=%s, length=%d",
                            "CControlDelegate::ReadFromMPFormat");
            }
          }
        }
      }
      if (piVar6 != (int *)0x0) {
        operator_delete(piVar6);
      }
      if (local_a8 != (FILE *)0x0) {
        fclose(local_a8);
      }
    }
  }
  return iVar9;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 FUN_18004f320(u_long *param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  u_long hostlong;
  void *_Str;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  wchar_t *_Filename;
  FILE *_File;
  undefined8 uVar7;
  undefined8 *puVar8;
  int iVar9;
  ulonglong uVar10;
  undefined4 uVar11;
  u_long *puVar12;
  ulonglong uVar13;
  undefined1 auStack_108 [32];
  undefined4 local_e8;
  undefined8 *local_e0;
  undefined8 *local_d8;
  u_long *local_d0;
  u_long *local_c8;
  undefined4 local_b8;
  FILE *local_b0;
  u_long local_a8;
  u_long local_a4;
  u_long local_a0;
  u_long local_9c;
  u_long local_98 [2];
  longlong local_90;
  undefined2 local_88 [8];
  undefined8 local_78;
  undefined8 local_70;
  undefined8 local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  iVar9 = 0;
  local_b8 = 0;
  _Filename = (wchar_t *)FUN_18003ee00(param_2);
  _File = _wfopen(_Filename,L"wb");
  local_b0 = _File;
  if (_File == (FILE *)0x0) {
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
    lVar3 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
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
    }
    else {
      iVar9 = *(int *)(lVar3 + 0x40);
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
      if (iVar9 < 5) {
        local_70 = 7;
        local_78 = 0;
        local_88[0] = 0;
        FUN_18003efa0(local_88,param_2,0,0xffffffffffffffff);
        local_d8 = (undefined8 *)FUN_1800dabb0(local_60,local_88,1);
        if (0xf < (ulonglong)local_d8[3]) {
          local_d8 = (undefined8 *)*local_d8;
        }
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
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
        local_e8 = 0xc84;
        local_e0 = param_3;
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] %s Open file error, file path=%s",
                      "CControlDelegate::WriteModuleData");
        if (0xf < local_48) {
          operator_delete(local_60[0]);
        }
      }
    }
    uVar11 = 0xe0000201;
  }
  else {
    iVar6 = setvbuf(_File,(char *)0x0,4,0);
    if ((iVar6 != 0) && (cVar5 = FUN_18001dbc0(4), cVar5 != '\0')) {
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
      local_e0 = (undefined8 *)FUN_180006450(param_3);
      local_e8 = 0xc8b;
      FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] %s Set _IONB failed",
                    "CControlDelegate::WriteModuleData");
    }
    local_a0 = htonl((uint)(1 < DAT_1802a66bc));
    fwrite(&local_a0,1,4,_File);
    local_a4 = htonl(*param_1);
    fwrite(&local_a4,1,4,_File);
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
    lVar3 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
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
    }
    else {
      iVar6 = *(int *)(lVar3 + 0x40);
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
      if (iVar6 < 2) {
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
        local_e0 = (undefined8 *)FUN_180006450(param_3);
        local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,*param_1);
        local_e8 = 0xc97;
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Totally parameter count: %d",
                      "CControlDelegate::WriteModuleData");
      }
    }
    if (0 < (int)*param_1) {
      do {
        puVar12 = param_1 + (longlong)iVar9 * 0x161 + 1;
        fwrite(puVar12,1,0x104,_File);
        fwrite(puVar12 + 0x41,1,0x400,_File);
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
        lVar3 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar3 == 0) {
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
        }
        else {
          iVar6 = *(int *)(lVar3 + 0x40);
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
          _File = local_b0;
          if (iVar6 < 2) {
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
            local_e0 = (undefined8 *)FUN_180006450(param_3);
            local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,iVar9);
            local_e8 = 0xca0;
            local_d0 = puVar12;
            local_c8 = puVar12 + 0x41;
            FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s Write key->value[%d]: %s --> %s",
                          "CControlDelegate::WriteModuleData");
            _File = local_b0;
          }
        }
        iVar9 = iVar9 + 1;
      } while (iVar9 < (int)*param_1);
    }
    uVar10 = 0;
    local_98[0] = htonl(param_1[0x16122]);
    fwrite(local_98,1,4,_File);
    if (param_1[0x16122] == 1) {
      hostlong = param_1[0x16124];
      local_9c = htonl(hostlong);
      fwrite(&local_9c,1,4,_File);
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
      lVar3 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar3 == 0) {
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
      }
      else {
        iVar9 = *(int *)(lVar3 + 0x40);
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
        _File = local_b0;
        if (iVar9 < 2) {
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
          local_e0 = (undefined8 *)FUN_180006450(param_3);
          local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,hostlong);
          local_e8 = 0xcb4;
          FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s User custom data, block number=%d",
                        "CControlDelegate::WriteModuleData");
          _File = local_b0;
        }
      }
      uVar11 = local_b8;
      local_90 = (longlong)(int)hostlong;
      if (0 < (int)hostlong) {
        param_1 = param_1 + 0x1616a;
        uVar13 = uVar10;
        do {
          puVar12 = param_1 + -0x44;
          local_a8 = htonl(*param_1);
          fwrite(puVar12,1,0x104,_File);
          fwrite(&local_a8,1,4,_File);
          _Str = *(void **)(param_1 + -2);
          iVar9 = (int)uVar10;
          if (_Str == (void *)0x0) {
LAB_18004fc09:
            if (*param_1 != 0) {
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
              lVar3 = DAT_1802b2238;
              if (DAT_1802b2240 != (longlong *)0x0) {
                LOCK();
                *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                UNLOCK();
              }
              if (lVar3 == 0) {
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
              }
              else {
                iVar6 = *(int *)(lVar3 + 0x40);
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
                if (iVar6 < 5) {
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
                  local_e0 = (undefined8 *)FUN_180006450(param_3);
                  local_c8 = (u_long *)CONCAT44(local_c8._4_4_,*param_1);
                  local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,iVar9);
                  local_e8 = 0xccc;
                  local_d0 = puVar12;
                  FUN_180015b40(&DAT_1802b2230,4,
                                "[%s@%d] %s User custom data error, length != 0 but data is null, index=%d, name=%s, length=%d"
                                ,"CControlDelegate::WriteModuleData");
                }
              }
              uVar11 = 0xe0000018;
              break;
            }
          }
          else if ((int)*param_1 < 1) {
            if (_Str == (void *)0x0) goto LAB_18004fc09;
          }
          else {
            fwrite(_Str,1,(longlong)(int)*param_1,_File);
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
          plVar4 = DAT_1802b2240;
          lVar3 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar3 == 0) {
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
          }
          else {
            iVar6 = *(int *)(lVar3 + 0x40);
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
            _File = local_b0;
            if (iVar6 < 2) {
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
              local_e0 = (undefined8 *)FUN_180006450(param_3);
              local_c8 = (u_long *)CONCAT44(local_c8._4_4_,*param_1);
              local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,iVar9);
              local_e8 = 0xcd3;
              local_d0 = puVar12;
              FUN_180015b40(&DAT_1802b2230,1,
                            "[%s@%d] %s User custom data, index=%d, name=%s, length=%d",
                            "CControlDelegate::WriteModuleData");
              _File = local_b0;
            }
          }
          uVar10 = (ulonglong)(iVar9 + 1);
          uVar13 = uVar13 + 1;
          param_1 = param_1 + 0x46;
          uVar11 = local_b8;
        } while ((longlong)uVar13 < local_90);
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
      plVar4 = DAT_1802b2240;
      lVar3 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar3 == 0) {
        uVar11 = local_b8;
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
            uVar11 = local_b8;
            if (*piVar2 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
              uVar11 = local_b8;
            }
          }
        }
      }
      else {
        iVar9 = *(int *)(lVar3 + 0x40);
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
        uVar11 = local_b8;
        if (iVar9 < 2) {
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
          local_e0 = (undefined8 *)FUN_180006450(param_3);
          local_e8 = 0xcd8;
          FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] %s No user custom data",
                        "CControlDelegate::WriteModuleData");
          uVar11 = local_b8;
        }
      }
    }
    iVar9 = fflush(_File);
    if (iVar9 != 0) {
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
      lVar3 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar3 == 0) {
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
      }
      else {
        iVar9 = *(int *)(lVar3 + 0x40);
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
        if (iVar9 < 5) {
          puVar8 = param_3;
          if (0xf < (ulonglong)param_3[3]) {
            puVar8 = (undefined8 *)*param_3;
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
          local_e8 = 0xce1;
          local_e0 = puVar8;
          FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] %s Flush file failed",
                        "CControlDelegate::WriteModuleData");
        }
      }
    }
    iVar9 = fclose(_File);
    if (iVar9 != 0) {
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
      lVar3 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar3 == 0) {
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
      }
      else {
        iVar9 = *(int *)(lVar3 + 0x40);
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
        if (iVar9 < 5) {
          if (0xf < (ulonglong)param_3[3]) {
            param_3 = (undefined8 *)*param_3;
          }
          uVar7 = FUN_18001db50();
          local_e8 = 0xce5;
          local_e0 = param_3;
          FUN_180015b40(uVar7,4,"[%s@%d] %s Close file failed","CControlDelegate::WriteModuleData");
        }
      }
    }
  }
  return uVar11;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800801a0(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  double dVar3;
  double dVar4;
  double dVar5;
  longlong lVar6;
  char cVar7;
  DWORD DVar8;
  int iVar9;
  BOOL BVar10;
  undefined8 uVar11;
  LARGE_INTEGER LVar12;
  longlong *plVar13;
  longlong *plVar14;
  longlong lVar15;
  longlong *plVar16;
  LARGE_INTEGER LVar17;
  undefined1 auStack_198 [32];
  undefined4 local_178;
  longlong local_170;
  double local_168;
  longlong local_158 [3];
  longlong *local_140;
  LARGE_INTEGER local_138;
  longlong *local_130;
  longlong *local_128;
  longlong local_120;
  undefined1 local_118 [24];
  longlong *local_100;
  longlong *local_f8;
  longlong local_f0;
  longlong *local_e8;
  undefined8 local_e0;
  longlong local_d8;
  longlong local_d0;
  longlong local_c8 [3];
  longlong *local_b0;
  undefined1 local_a8 [48];
  longlong *local_78;
  ulonglong local_68;
  
  local_e0 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  cVar7 = FUN_18001dbc0(2);
  if (cVar7 != '\0') {
    uVar11 = FUN_18001db50();
    local_178 = 0x72;
    FUN_180015b40(uVar11,2,"[%s@%d] Delay thread start","CDelayQueue::DelayThread");
  }
  dVar5 = DAT_18023a738;
  dVar4 = DAT_18023a6d0;
  if (*(char *)(param_1 + 0x110) != '\0') {
    LVar17.QuadPart = 0;
    do {
      if (*(longlong *)(param_1 + 0x28) == *(longlong *)(param_1 + 0x30)) {
        DVar8 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x100),0xffffffff);
        if ((DVar8 & 0xffffff7f) != 0) {
          if (DVar8 == 0x102) {
            DVar8 = 0x102;
          }
          else {
            DVar8 = GetLastError();
            if (DVar8 == 0) goto LAB_18008084f;
          }
          cVar7 = FUN_18001dbc0(4);
          if (cVar7 != '\0') {
            uVar11 = FUN_18001db50();
            local_170 = CONCAT44(local_170._4_4_,DVar8);
            local_178 = 0x7a;
            FUN_180015b40(uVar11,4,"[%s@%d] wait event fail, nRet = %x","CDelayQueue::DelayThread");
          }
        }
      }
      else {
        local_b0 = (longlong *)0x0;
        local_f0 = param_1;
        iVar9 = _Mtx_lock(param_1);
        if (iVar9 != 0) {
          std::_Throw_C_error(iVar9);
        }
        if (*(longlong *)(param_1 + 0x28) != *(longlong *)(param_1 + 0x30)) {
          do {
            plVar13 = *(longlong **)(param_1 + 0x28);
            local_d8 = *plVar13;
            local_d0 = plVar13[1];
            if (local_c8 != plVar13 + 2) {
              if (local_b0 != (longlong *)0x0) {
                (**(code **)(*local_b0 + 0x20))
                          (local_b0,CONCAT71((int7)((ulonglong)local_c8 >> 8),local_b0 != local_c8))
                ;
                local_b0 = (longlong *)0x0;
              }
              plVar14 = (longlong *)plVar13[5];
              if (plVar14 == (longlong *)0x0) {
                local_b0 = (longlong *)0x0;
              }
              else {
                if (plVar14 == plVar13 + 2) {
                  plVar13 = local_c8;
                }
                else {
                  plVar13 = (longlong *)0x0;
                }
                local_b0 = (longlong *)(**(code **)*plVar14)(plVar14,plVar13);
              }
            }
            cVar7 = FUN_180080b50(param_1,local_d0,0);
            lVar15 = local_d8;
            if (cVar7 == '\0') {
              BVar10 = QueryPerformanceCounter(&local_138);
              LVar12 = local_138;
              if (BVar10 == 0) {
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
                plVar13 = DAT_1802b2240;
                lVar6 = DAT_1802b2238;
                if (DAT_1802b2240 != (longlong *)0x0) {
                  LOCK();
                  *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                  UNLOCK();
                }
                LVar12.QuadPart = LVar17.QuadPart;
                if (lVar6 == 0) {
                  if (plVar13 != (longlong *)0x0) {
                    LOCK();
                    plVar14 = plVar13 + 1;
                    *(int *)plVar14 = (int)*plVar14 + -1;
                    UNLOCK();
                    if ((int)*plVar14 == 0) {
                      (**(code **)*plVar13)(plVar13);
                      LOCK();
                      piVar1 = (int *)((longlong)plVar13 + 0xc);
                      *piVar1 = *piVar1 + -1;
                      UNLOCK();
                      if (*piVar1 == 0) {
                        (**(code **)(*plVar13 + 8))(plVar13);
                      }
                    }
                  }
                }
                else {
                  iVar9 = *(int *)(lVar6 + 0x40);
                  if (plVar13 != (longlong *)0x0) {
                    LOCK();
                    plVar14 = plVar13 + 1;
                    *(int *)plVar14 = (int)*plVar14 + -1;
                    UNLOCK();
                    if ((int)*plVar14 == 0) {
                      (**(code **)*plVar13)(plVar13);
                      LOCK();
                      piVar1 = (int *)((longlong)plVar13 + 0xc);
                      *piVar1 = *piVar1 + -1;
                      UNLOCK();
                      if (*piVar1 == 0) {
                        (**(code **)(*plVar13 + 8))(plVar13);
                      }
                    }
                  }
                  if (iVar9 < 5) {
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
                    local_178 = 0x14a;
                    FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Get counter fail",
                                  "CDelayQueue::GetCurrentCounter");
                  }
                }
              }
              dVar3 = ((double)(lVar15 - (longlong)LVar12) / (double)*(longlong *)(param_1 + 0xf0))
                      * dVar5;
              if (dVar4 <= dVar3) break;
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
              plVar13 = DAT_1802b2240;
              lVar15 = DAT_1802b2238;
              if (DAT_1802b2240 != (longlong *)0x0) {
                LOCK();
                *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
                UNLOCK();
              }
              if (lVar15 == 0) {
                if (plVar13 != (longlong *)0x0) {
                  LOCK();
                  plVar14 = plVar13 + 1;
                  *(int *)plVar14 = (int)*plVar14 + -1;
                  UNLOCK();
                  if ((int)*plVar14 == 0) {
                    (**(code **)*plVar13)(plVar13);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar13 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    if (*piVar1 == 0) {
                      (**(code **)(*plVar13 + 8))(plVar13);
                    }
                  }
                }
              }
              else {
                iVar9 = *(int *)(lVar15 + 0x40);
                if (plVar13 != (longlong *)0x0) {
                  LOCK();
                  plVar14 = plVar13 + 1;
                  *(int *)plVar14 = (int)*plVar14 + -1;
                  UNLOCK();
                  if ((int)*plVar14 == 0) {
                    (**(code **)*plVar13)(plVar13);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar13 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    if (*piVar1 == 0) {
                      (**(code **)(*plVar13 + 8))(plVar13);
                    }
                  }
                }
                if (iVar9 < 3) {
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
                  local_170 = local_d0;
                  local_178 = 0x97;
                  local_168 = dVar3;
                  FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Do task with event %p, time diff %lfms",
                                "CDelayQueue::DelayThread");
                }
              }
              local_e8 = local_158;
              local_120 = param_1;
              plVar13 = (longlong *)FUN_1800821c0(local_a8);
              local_140 = (longlong *)0x0;
              plVar14 = operator_new(0x50);
              if (plVar14 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
                std::_Xbad_alloc();
              }
              *plVar14 = (longlong)
                         std::
                         _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CDelayQueue::*)(DelayTask)___ptr64,int,CDelayQueue,DelayTask>,CDelayQueue*___ptr64_const,DelayTask&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
                         ::vftable;
              plVar14[1] = *plVar13;
              plVar14[2] = plVar13[1];
              plVar14[3] = plVar13[2];
              local_128 = plVar14 + 4;
              plVar14[7] = 0;
              plVar2 = (longlong *)plVar13[6];
              local_130 = plVar14;
              local_f8 = plVar14;
              if (plVar2 == (longlong *)0x0) {
                plVar14[7] = 0;
              }
              else {
                plVar16 = local_128;
                if (plVar2 != plVar13 + 3) {
                  plVar16 = (longlong *)0x0;
                }
                lVar15 = (**(code **)*plVar2)(plVar2,plVar16);
                plVar14[7] = lVar15;
              }
              plVar14[8] = plVar13[7];
              local_128 = local_158;
              local_140 = plVar14;
              if ((DAT_1802b3980 & 1) == 0) {
                DAT_1802b3980 = DAT_1802b3980 | 1;
                FUN_18015adb0();
                atexit(FUN_180202e30);
              }
              local_130 = (longlong *)local_118;
              local_100 = (longlong *)0x0;
              if (local_140 == (longlong *)0x0) {
                local_100 = (longlong *)0x0;
              }
              else {
                plVar13 = local_140;
                if (local_140 == local_158) {
                  local_100 = (longlong *)(**(code **)(*local_140 + 8))(local_140,local_118);
                  if (local_140 == (longlong *)0x0) goto LAB_1800807b1;
                  (**(code **)(*local_140 + 0x20))
                            (local_140,
                             CONCAT71((int7)((ulonglong)local_158 >> 8),local_140 != local_158));
                  plVar13 = local_100;
                }
                local_100 = plVar13;
                local_140 = (longlong *)0x0;
              }
LAB_1800807b1:
              FUN_1800fbd60(&DAT_1802b3998);
              if (local_140 != (longlong *)0x0) {
                (**(code **)(*local_140 + 0x20))();
                local_140 = (longlong *)0x0;
              }
              if (local_78 != (longlong *)0x0) {
                (**(code **)(*local_78 + 0x20))();
              }
            }
            FUN_1800815a0(param_1 + 0x28);
          } while (*(longlong *)(param_1 + 0x28) != *(longlong *)(param_1 + 0x30));
        }
        iVar9 = _Mtx_unlock(param_1);
        if (iVar9 != 0) {
          std::_Throw_C_error(iVar9);
        }
        FUN_1800809e0(param_1);
        if (local_b0 != (longlong *)0x0) {
          (**(code **)(*local_b0 + 0x20))();
        }
      }
LAB_18008084f:
    } while (*(char *)(param_1 + 0x110) != '\0');
  }
  BVar10 = SetEvent(*(HANDLE *)(param_1 + 0x108));
  if (BVar10 == 0) {
    GetLastError();
  }
  cVar7 = FUN_18001dbc0(2);
  if (cVar7 != '\0') {
    uVar11 = FUN_18001db50();
    local_178 = 0xa7;
    FUN_180015b40(uVar11,2,"[%s@%d] Delay thread end","CDelayQueue::DelayThread");
  }
  return 0;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 FUN_180051de0(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  SIZE_T dwNumberOfBytesToMap;
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  char cVar10;
  BOOL BVar11;
  u_long uVar12;
  u_long uVar13;
  undefined8 uVar14;
  longlong lVar15;
  LPCSTR _Src;
  HANDLE hFileMappingObject;
  LPVOID pvVar16;
  undefined8 *puVar17;
  LPCSTR lpName;
  void *_Dst;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 uVar18;
  undefined1 auStackY_1f8 [32];
  undefined4 local_1b8;
  LARGE_INTEGER local_1a8;
  longlong local_1a0;
  undefined8 local_198;
  longlong local_190;
  LARGE_INTEGER local_188;
  LARGE_INTEGER local_180;
  LARGE_INTEGER local_178;
  undefined2 local_170 [8];
  undefined8 local_160;
  undefined8 local_158;
  undefined2 local_150 [8];
  undefined8 local_140;
  undefined8 local_138;
  undefined2 local_130 [8];
  undefined8 local_120;
  undefined8 local_118;
  undefined2 local_110 [8];
  undefined8 local_100;
  undefined8 local_f8;
  undefined8 local_f0;
  void *local_e8 [3];
  ulonglong local_d0;
  void *local_c8 [3];
  ulonglong local_b0;
  void *local_a8 [3];
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  ulonglong local_68;
  
  local_f0 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStackY_1f8;
  local_198 = param_2;
  local_190 = param_3;
  BVar11 = QueryPerformanceFrequency(&local_180);
  uVar18 = extraout_XMM0_Da;
  if ((BVar11 != 0) &&
     (BVar11 = QueryPerformanceCounter(&local_178), uVar18 = extraout_XMM0_Da_00, BVar11 != 0)) {
    uVar18 = SUB84((double)local_180.QuadPart,0);
  }
  local_1b8 = 0;
  if (((*(longlong *)(param_3 + 0x20) != 0) &&
      (cVar10 = FUN_1800587e0(uVar18,param_3), uVar18 = extraout_XMM0_Da_01, cVar10 != '\0')) &&
     (cVar10 = FUN_18001dbc0(4), uVar18 = extraout_XMM0_Da_02, cVar10 != '\0')) {
    uVar14 = FUN_18001db50();
    uVar18 = FUN_180015b40(uVar14,4,"[%s@%d] Release solution shared memory failed",
                           "CControlDelegate::WriteCacheToSharedMem");
  }
  lVar15 = FUN_180052ad0(uVar18,param_3);
  dwNumberOfBytesToMap = lVar15 + 0x10;
  local_1a0 = lVar15;
  if (dwNumberOfBytesToMap == 0xffffffffffffffff) {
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
    plVar8 = DAT_1802b2240;
    lVar15 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar15 == 0) {
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar15 + 0x40);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
      if (iVar3 < 5) {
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
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Solution data size too big, exceed limit",
                      "CControlDelegate::WriteCacheToSharedMem");
      }
    }
    local_1b8 = 0xe000001a;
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
    plVar8 = DAT_1802b2240;
    lVar7 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar7 == 0) {
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar7 + 0x40);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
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
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Solution data size=%d, header size=%d",
                      "CControlDelegate::WriteCacheToSharedMem");
      }
    }
    local_158 = 7;
    local_160 = 0;
    local_170[0] = 0;
    FUN_18003efa0(local_170,param_2,0,0xffffffffffffffff);
    _Src = (LPCSTR)FUN_1800dabb0(local_e8,local_170,1);
    lpName = (LPCSTR)(param_3 + 0x38);
    if (lpName != _Src) {
      if (0xf < *(ulonglong *)(param_3 + 0x50)) {
        operator_delete(*(void **)lpName);
      }
      *(undefined8 *)(param_3 + 0x50) = 0xf;
      *(undefined8 *)(param_3 + 0x48) = 0;
      *lpName = '\0';
      if (*(ulonglong *)(_Src + 0x18) < 0x10) {
        if (*(longlong *)(_Src + 0x10) + 1U != 0) {
          memmove(lpName,_Src,*(longlong *)(_Src + 0x10) + 1U);
        }
      }
      else {
        *(undefined8 *)lpName = *(undefined8 *)_Src;
        _Src[0] = '\0';
        _Src[1] = '\0';
        _Src[2] = '\0';
        _Src[3] = '\0';
        _Src[4] = '\0';
        _Src[5] = '\0';
        _Src[6] = '\0';
        _Src[7] = '\0';
      }
      *(undefined8 *)(param_3 + 0x48) = *(undefined8 *)(_Src + 0x10);
      *(undefined8 *)(param_3 + 0x50) = *(undefined8 *)(_Src + 0x18);
      _Src[0x18] = '\x0f';
      _Src[0x19] = '\0';
      _Src[0x1a] = '\0';
      _Src[0x1b] = '\0';
      _Src[0x1c] = '\0';
      _Src[0x1d] = '\0';
      _Src[0x1e] = '\0';
      _Src[0x1f] = '\0';
      _Src[0x10] = '\0';
      _Src[0x11] = '\0';
      _Src[0x12] = '\0';
      _Src[0x13] = '\0';
      _Src[0x14] = '\0';
      _Src[0x15] = '\0';
      _Src[0x16] = '\0';
      _Src[0x17] = '\0';
      *_Src = '\0';
    }
    if (0xf < local_d0) {
      operator_delete(local_e8[0]);
    }
    *(SIZE_T *)(param_3 + 0x30) = dwNumberOfBytesToMap;
    if (0xf < *(ulonglong *)(param_3 + 0x50)) {
      lpName = *(LPCSTR *)lpName;
    }
    hFileMappingObject =
         CreateFileMappingA((HANDLE)0xffffffffffffffff,(LPSECURITY_ATTRIBUTES)0x0,4,
                            (DWORD)(dwNumberOfBytesToMap >> 0x20),(DWORD)dwNumberOfBytesToMap,lpName
                           );
    GetLastError();
    *(HANDLE *)(param_3 + 0x20) = hFileMappingObject;
    if (hFileMappingObject == (HANDLE)0x0) {
      cVar10 = FUN_18001dbc0(4);
      if (cVar10 != '\0') {
        local_f8 = 7;
        local_100 = 0;
        local_110[0] = 0;
        FUN_18003efa0(local_110,param_2,0,0xffffffffffffffff);
        FUN_1800dabb0(local_a8,local_110,1);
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
        FUN_180015b40(&DAT_1802b2230,4,
                      "[%s@%d] CreateFileMapping failed, name=%s, size=%d, sys error=%d",
                      "CControlDelegate::WriteCacheToSharedMem");
        if (0xf < local_90) {
          operator_delete(local_a8[0]);
        }
      }
    }
    else {
      pvVar16 = MapViewOfFile(hFileMappingObject,0xf001f,0,0,dwNumberOfBytesToMap);
      GetLastError();
      *(LPVOID *)(param_3 + 0x28) = pvVar16;
      if (pvVar16 != (LPVOID)0x0) {
        uVar12 = FUN_180061600();
        uVar12 = htonl(uVar12);
        *(u_long *)((longlong)pvVar16 + 0x10) = uVar12;
        uVar12 = htonl(*(u_long *)(param_3 + 0x10));
        *(u_long *)((longlong)pvVar16 + 0x14) = uVar12;
        _Dst = (void *)((longlong)pvVar16 + 0x18);
        cVar10 = FUN_18001dbc0(1);
        if (cVar10 != '\0') {
          uVar14 = FUN_18001db50();
          FUN_180015b40(uVar14,1,"[%s@%d] Solution file version=%d, module number=%d",
                        "CControlDelegate::WriteCacheToSharedMem");
        }
        puVar5 = *(undefined8 **)(param_3 + 8);
        puVar6 = (undefined8 *)*puVar5;
        while (puVar6 != puVar5) {
          puVar17 = puVar6 + 4;
          memset(_Dst,0,0x80);
          if (0xf < (ulonglong)puVar6[7]) {
            puVar17 = (undefined8 *)*puVar17;
          }
          memcpy(_Dst,puVar17,puVar6[6]);
          uVar12 = *(u_long *)(puVar6 + 10);
          uVar13 = htonl(uVar12);
          *(u_long *)((longlong)_Dst + 0x80) = uVar13;
          memcpy((void *)((longlong)_Dst + 0x84),(void *)puVar6[8],(longlong)(int)uVar12);
          _Dst = (void *)((longlong)_Dst + 0x84 + (longlong)(int)uVar12);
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
          plVar8 = DAT_1802b2240;
          lVar15 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar15 == 0) {
            if (plVar8 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar8 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar8)(plVar8);
                LOCK();
                piVar2 = (int *)((longlong)plVar8 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar8 + 8))(plVar8);
                }
              }
            }
          }
          else {
            iVar3 = *(int *)(lVar15 + 0x40);
            if (plVar8 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar8 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar8)(plVar8);
                LOCK();
                piVar2 = (int *)((longlong)plVar8 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar8 + 8))(plVar8);
                }
              }
            }
            if (iVar3 < 3) {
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
              FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Write [%s] --> %d bytes",
                            "CControlDelegate::WriteCacheToSharedMem");
            }
          }
          lVar15 = local_1a0;
          param_3 = local_190;
          if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
            puVar17 = (undefined8 *)puVar6[2];
            if (*(char *)((longlong)puVar17 + 0x19) == '\0') {
              cVar10 = *(char *)((longlong)*puVar17 + 0x19);
              puVar6 = puVar17;
              puVar17 = (undefined8 *)*puVar17;
              while (cVar10 == '\0') {
                cVar10 = *(char *)((longlong)*puVar17 + 0x19);
                puVar6 = puVar17;
                puVar17 = (undefined8 *)*puVar17;
              }
            }
            else {
              cVar10 = *(char *)((longlong)puVar6[1] + 0x19);
              puVar9 = (undefined8 *)puVar6[1];
              puVar17 = puVar6;
              while ((puVar6 = puVar9, cVar10 == '\0' && (puVar17 == (undefined8 *)puVar6[2]))) {
                cVar10 = *(char *)((longlong)puVar6[1] + 0x19);
                puVar9 = (undefined8 *)puVar6[1];
                puVar17 = puVar6;
              }
            }
          }
        }
        **(longlong **)(param_3 + 0x28) = lVar15;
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
        plVar8 = DAT_1802b2240;
        lVar15 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar15 == 0) {
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar8 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar8 + 8))(plVar8);
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar15 + 0x40);
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar8 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar8 + 8))(plVar8);
              }
            }
          }
          if (iVar3 < 3) {
            local_138 = 7;
            local_140 = 0;
            local_150[0] = 0;
            FUN_18003efa0(local_150,local_198,0,0xffffffffffffffff);
            FUN_1800dabb0(local_88,local_150,1);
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
            FUN_180015b40(&DAT_1802b2230,2,
                          "[%s@%d] Write totally %lld bytes data to shared memory[%s]",
                          "CControlDelegate::WriteCacheToSharedMem");
            if (0xf < local_70) {
              operator_delete(local_88[0]);
            }
          }
        }
        goto LAB_1800528df;
      }
      cVar10 = FUN_18001dbc0(4);
      if (cVar10 != '\0') {
        local_118 = 7;
        local_120 = 0;
        local_130[0] = 0;
        FUN_18003efa0(local_130,param_2,0,0xffffffffffffffff);
        FUN_1800dabb0(local_c8,local_130,1);
        uVar14 = FUN_18001db50();
        FUN_180015b40(uVar14,4,"[%s@%d] MapViewOfFile failed, name=%s, size=%d, sys error=%d",
                      "CControlDelegate::WriteCacheToSharedMem");
        if (0xf < local_b0) {
          operator_delete(local_c8[0]);
          local_1b8 = 0xe0000015;
          goto LAB_1800528df;
        }
      }
    }
    local_1b8 = 0xe0000015;
  }
LAB_1800528df:
  BVar11 = QueryPerformanceFrequency(&local_1a8);
  if (BVar11 != 0) {
    QueryPerformanceCounter(&local_188);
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
  plVar8 = DAT_1802b2240;
  lVar15 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar15 == 0) {
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar8 + 1;
      lVar15 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar15 == 1) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar2 = (int *)((longlong)plVar8 + 0xc);
        iVar3 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
  }
  else {
    iVar3 = *(int *)(lVar15 + 0x40);
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar8 + 1;
      lVar15 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar15 == 1) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar2 = (int *)((longlong)plVar8 + 0xc);
        iVar4 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar4 == 1) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
    if (iVar3 < 3) {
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
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [time]Write cache operation used %.3f ms",
                    "CControlDelegate::WriteCacheToSharedMem");
    }
  }
  return local_1b8;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800afa80(longlong *param_1,ulonglong param_2,int param_3,ulonglong *param_4)

{
  longlong *plVar1;
  longlong *plVar2;
  int *piVar3;
  char cVar4;
  code *pcVar5;
  undefined1 auVar6 [16];
  int iVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined8 *puVar13;
  undefined8 uVar14;
  undefined4 uVar15;
  undefined1 auStack_158 [32];
  longlong local_138;
  ulonglong local_130;
  int local_128;
  undefined8 *local_120;
  undefined8 *local_118;
  int local_108 [2];
  uint local_100 [2];
  ulonglong *local_f8;
  undefined8 *local_f0;
  longlong *local_e8;
  uint *local_e0;
  undefined8 *local_d8;
  int *local_d0;
  undefined8 *local_c8;
  undefined8 local_c0;
  ulonglong local_b8;
  ulonglong local_b0;
  undefined8 local_a8;
  undefined8 local_a0;
  undefined8 local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_50;
  
  local_c0 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  local_e8 = param_1 + 4;
  local_108[0] = param_3;
  iVar7 = _Mtx_lock();
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  puVar9 = (undefined8 *)*param_1;
  cVar4 = *(char *)((longlong)puVar9[1] + 0x19);
  puVar13 = puVar9;
  puVar10 = (undefined8 *)puVar9[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar10 + 4) < local_108[0]) {
      puVar11 = (undefined8 *)puVar10[2];
      puVar10 = puVar13;
    }
    else {
      puVar11 = (undefined8 *)*puVar10;
    }
    puVar13 = puVar10;
    puVar10 = puVar11;
    cVar4 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar13 == puVar9) || (local_108[0] < *(int *)(puVar13 + 4))) {
    local_d0 = local_108;
    local_138 = FUN_1800b1ee0(param_1);
    FUN_1800b1f60(param_1,&local_d8,puVar13,local_138 + 0x20);
    puVar13 = local_d8;
  }
  plVar1 = puVar13 + 5;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = param_2;
  lVar12 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar6,8);
  iVar7 = (int)((param_2 - lVar12 >> 1) + lVar12 >> 0x19);
  if (iVar7 == 0) {
    local_100[0] = (uint)(0x13fffff < param_2);
  }
  else {
    local_100[0] = iVar7 + 1;
  }
  puVar9 = (undefined8 *)*plVar1;
  cVar4 = *(char *)((longlong)puVar9[1] + 0x19);
  puVar13 = puVar9;
  puVar10 = (undefined8 *)puVar9[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar10 + 4) < (int)local_100[0]) {
      puVar11 = (undefined8 *)puVar10[2];
      puVar10 = puVar13;
    }
    else {
      puVar11 = (undefined8 *)*puVar10;
    }
    puVar13 = puVar10;
    puVar10 = puVar11;
    cVar4 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar13 == puVar9) || ((int)local_100[0] < *(int *)(puVar13 + 4))) {
    local_e0 = local_100;
    local_138 = FUN_1800b2440(plVar1,local_100[0],&local_e0);
    FUN_1800b24c0(plVar1,&local_c8,puVar13,local_138 + 0x20);
    puVar13 = local_c8;
  }
  plVar1 = puVar13 + 5;
  uVar14 = 0;
  puVar9 = *(undefined8 **)*plVar1;
  do {
    if (puVar9 == (undefined8 *)*plVar1) {
      local_b8 = 0;
      local_b0 = 0;
      local_a8 = 0;
      local_a0 = 0;
      local_98 = 0;
      local_b8 = FUN_1800af690(param_2,local_108[0]);
      if (local_b8 == 0) {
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
        plVar1 = DAT_1802b2240;
        lVar12 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar12 == 0) {
          if (plVar1 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar1 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar1)(plVar1);
              LOCK();
              piVar3 = (int *)((longlong)plVar1 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              if (*piVar3 == 0) {
                (**(code **)(*plVar1 + 8))(plVar1);
              }
            }
          }
        }
        else {
          iVar7 = *(int *)(lVar12 + 0x40);
          if (plVar1 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar1 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar1)(plVar1);
              LOCK();
              piVar3 = (int *)((longlong)plVar1 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              if (*piVar3 == 0) {
                (**(code **)(*plVar1 + 8))(plVar1);
              }
            }
          }
          if (iVar7 < 5) {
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
            local_138 = CONCAT44(local_138._4_4_,0x6c);
            FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Allocate memory failed",
                          "CMemoryPoolForProcess::AllocateMemory");
          }
        }
        uVar14 = 0xe0000003;
      }
      else {
        *param_4 = local_b8;
        local_a8 = CONCAT71(local_a8._1_7_,1);
        local_b0 = param_2;
        uVar15 = _ftime64_s(&local_a0);
        lVar12 = *plVar1;
        lVar8 = FUN_1800b2710(uVar15,lVar12,*(undefined8 *)(lVar12 + 8),&local_b8);
        if (puVar13[6] == 0x492492492492491) {
          std::_Xlength_error("list<T> too long");
          pcVar5 = (code *)swi(3);
          uVar14 = (*pcVar5)();
          return uVar14;
        }
        puVar13[6] = puVar13[6] + 1;
        *(longlong *)(lVar12 + 8) = lVar8;
        **(longlong **)(lVar8 + 8) = lVar8;
        FUN_1800b1970(plVar1);
        param_1 = param_1 + 2;
        puVar9 = (undefined8 *)*param_1;
        puVar13 = puVar9;
        if (*(char *)((longlong)puVar9[1] + 0x19) == '\0') {
          puVar10 = (undefined8 *)puVar9[1];
          do {
            if ((ulonglong)puVar10[4] < *param_4) {
              puVar11 = (undefined8 *)puVar10[2];
            }
            else {
              puVar11 = (undefined8 *)*puVar10;
              puVar13 = puVar10;
            }
            puVar10 = puVar11;
          } while (*(char *)((longlong)puVar11 + 0x19) == '\0');
        }
        if ((puVar13 == puVar9) || (*param_4 < (ulonglong)puVar13[4])) {
          local_f8 = param_4;
          local_138 = FUN_1800b21b0(param_1);
          FUN_1800b21f0(param_1,&local_f0,puVar13,local_138 + 0x20);
          puVar13 = local_f0;
        }
        *(int *)(puVar13 + 5) = local_108[0];
      }
LAB_1800afe94:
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
      plVar1 = DAT_1802b2240;
      lVar12 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar12 == 0) {
        if (plVar1 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar1 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar1)(plVar1);
            LOCK();
            piVar3 = (int *)((longlong)plVar1 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            if (*piVar3 == 0) {
              (**(code **)(*plVar1 + 8))(plVar1);
            }
          }
        }
      }
      else {
        iVar7 = *(int *)(lVar12 + 0x40);
        if (plVar1 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar1 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar1)(plVar1);
            LOCK();
            piVar3 = (int *)((longlong)plVar1 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            if (*piVar3 == 0) {
              (**(code **)(*plVar1 + 8))(plVar1);
            }
          }
        }
        if (iVar7 < 1) {
          puVar9 = (undefined8 *)FUN_18008f870(local_70,uVar14);
          local_120 = (undefined8 *)FUN_18008f870(&local_90,*param_4);
          if (0xf < (ulonglong)puVar9[3]) {
            puVar9 = (undefined8 *)*puVar9;
          }
          if (0xf < (ulonglong)local_120[3]) {
            local_120 = (undefined8 *)*local_120;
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
          local_128 = local_108[0];
          local_138 = CONCAT44(local_138._4_4_,0x7e);
          local_130 = param_2;
          local_118 = puVar9;
          FUN_180015b40(&DAT_1802b2230,0,
                        "[%s@%d] Allocate pool memory size=%d, align=%d, addr=%s, code=%s",
                        "CMemoryPoolForProcess::AllocateMemory");
          if (0xf < local_78) {
            operator_delete((void *)CONCAT71(uStack_8f,local_90));
          }
          local_78 = 0xf;
          local_80 = 0;
          local_90 = 0;
          if (0xf < local_58) {
            operator_delete(local_70[0]);
          }
        }
      }
      iVar7 = _Mtx_unlock(local_e8);
      if (iVar7 != 0) {
        std::_Throw_C_error(iVar7);
      }
      return uVar14;
    }
    if ((*(char *)(puVar9 + 4) == '\0') && (param_2 <= (ulonglong)puVar9[3])) {
      *param_4 = puVar9[2];
      *(undefined1 *)(puVar9 + 4) = 1;
      _ftime64_s(puVar9 + 5);
      goto LAB_1800afe94;
    }
    puVar9 = (undefined8 *)*puVar9;
  } while( true );
}


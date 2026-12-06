
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800416c0(undefined8 param_1,undefined4 param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  char cVar8;
  int iVar9;
  undefined8 *_Dst;
  undefined8 *_Dst_00;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined8 *puVar14;
  int iVar15;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  undefined8 *local_b0;
  longlong local_a8;
  longlong *local_a0;
  longlong local_98;
  longlong *local_90;
  undefined8 *local_80;
  undefined8 *local_78;
  undefined8 local_70;
  void *local_68 [3];
  ulonglong local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
  local_70 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  local_78 = (undefined8 *)0x0;
  local_80 = (undefined8 *)0x0;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180110c70(&DAT_1802b2890,&local_a8,param_2);
  plVar6 = local_a0;
  if (local_a8 == 0) {
    if (local_a0 == (longlong *)0x0) {
      return -0x1ffffcfe;
    }
    LOCK();
    plVar1 = local_a0 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 != 0) {
      return -0x1ffffcfe;
    }
    (**(code **)*local_a0)(local_a0);
    LOCK();
    piVar2 = (int *)((longlong)plVar6 + 0xc);
    *piVar2 = *piVar2 + -1;
    iVar15 = *piVar2;
    UNLOCK();
LAB_18004177e:
    if (iVar15 == 0) {
      (**(code **)(*local_a0 + 8))();
    }
    return -0x1ffffcfe;
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180110c70(&DAT_1802b2890,&local_98,param_3);
  plVar6 = local_90;
  if (local_98 == 0) {
    if (local_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_90)(local_90);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_90 + 8))();
        }
      }
    }
    plVar6 = local_a0;
    if (local_a0 == (longlong *)0x0) {
      return -0x1ffffcfe;
    }
    LOCK();
    plVar1 = local_a0 + 1;
    lVar13 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar13 != 1) {
      return -0x1ffffcfe;
    }
    (**(code **)*local_a0)(local_a0);
    LOCK();
    piVar2 = (int *)((longlong)plVar6 + 0xc);
    iVar15 = *piVar2;
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    iVar15 = iVar15 + -1;
    goto LAB_18004177e;
  }
  _Dst = operator_new(0x611a8);
  local_78 = _Dst;
  _Dst_00 = operator_new(0x61198);
  local_80 = _Dst_00;
  memset(_Dst,0,0x611a8);
  memset(_Dst_00,0,0x61198);
  if (_Dst == (undefined8 *)0x0) {
    iVar15 = -0x1fffffff;
LAB_1800418ad:
    cVar8 = FUN_18001dbc0(4);
    if (cVar8 != '\0') {
      local_b0 = (undefined8 *)FUN_18008f870(local_68,iVar15);
      if (0xf < (ulonglong)local_b0[3]) {
        local_b0 = (undefined8 *)*local_b0;
      }
      uVar10 = FUN_18001db50();
      local_b8 = 0x1ca;
      FUN_180015b40(uVar10,4,
                    "[%s@%d] Call #SaveModuleData# data interface in loop module, but it returns error, code=%s"
                    ,"CControlDelegate::CopyLoopNodeParam");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
    plVar6 = local_90;
    if (local_90 == (longlong *)0x0) goto LAB_18004194b;
    LOCK();
    plVar1 = local_90 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 != 0) goto LAB_18004194b;
    (**(code **)*local_90)(local_90);
    LOCK();
    piVar2 = (int *)((longlong)plVar6 + 0xc);
    *piVar2 = *piVar2 + -1;
    iVar9 = *piVar2;
    UNLOCK();
  }
  else {
    iVar15 = FUN_1800ad9f0(local_a8,_Dst);
    if (iVar15 != 0) goto LAB_1800418ad;
    lVar13 = 0xc22;
    puVar14 = _Dst;
    puVar7 = _Dst_00;
    do {
      puVar12 = puVar7;
      puVar11 = puVar14;
      uVar10 = puVar11[1];
      *puVar12 = *puVar11;
      puVar12[1] = uVar10;
      uVar10 = puVar11[3];
      puVar12[2] = puVar11[2];
      puVar12[3] = uVar10;
      uVar10 = puVar11[5];
      puVar12[4] = puVar11[4];
      puVar12[5] = uVar10;
      uVar10 = puVar11[7];
      puVar12[6] = puVar11[6];
      puVar12[7] = uVar10;
      uVar10 = puVar11[9];
      puVar12[8] = puVar11[8];
      puVar12[9] = uVar10;
      uVar10 = puVar11[0xb];
      puVar12[10] = puVar11[10];
      puVar12[0xb] = uVar10;
      uVar10 = puVar11[0xd];
      puVar12[0xc] = puVar11[0xc];
      puVar12[0xd] = uVar10;
      uVar3 = *(undefined4 *)((longlong)puVar11 + 0x74);
      uVar4 = *(undefined4 *)(puVar11 + 0xf);
      uVar5 = *(undefined4 *)((longlong)puVar11 + 0x7c);
      *(undefined4 *)(puVar12 + 0xe) = *(undefined4 *)(puVar11 + 0xe);
      *(undefined4 *)((longlong)puVar12 + 0x74) = uVar3;
      *(undefined4 *)(puVar12 + 0xf) = uVar4;
      *(undefined4 *)((longlong)puVar12 + 0x7c) = uVar5;
      lVar13 = lVar13 + -1;
      puVar14 = puVar11 + 0x10;
      puVar7 = puVar12 + 0x10;
    } while (lVar13 != 0);
    uVar3 = *(undefined4 *)((longlong)puVar11 + 0x84);
    uVar4 = *(undefined4 *)(puVar11 + 0x11);
    uVar5 = *(undefined4 *)((longlong)puVar11 + 0x8c);
    *(undefined4 *)(puVar12 + 0x10) = *(undefined4 *)(puVar11 + 0x10);
    *(undefined4 *)((longlong)puVar12 + 0x84) = uVar3;
    *(undefined4 *)(puVar12 + 0x11) = uVar4;
    *(undefined4 *)((longlong)puVar12 + 0x8c) = uVar5;
    puVar12[0x12] = puVar11[0x12];
    if ((DAT_1802b4580 & 1) == 0) {
      DAT_1802b4580 = DAT_1802b4580 | 1;
      DAT_1802b45a0 = 0xf;
      _DAT_1802b4598 = 0;
      DAT_1802b4588._0_1_ = 0;
      FUN_180006300(&DAT_1802b4588,&DAT_18021cf35,0);
      atexit(FUN_180203600);
    }
    puVar14 = &DAT_1802b4588;
    if (0xf < DAT_1802b45a0) {
      puVar14 = (undefined8 *)CONCAT71(DAT_1802b4588._1_7_,(undefined1)DAT_1802b4588);
    }
    _Dst_00[0xc21b] = puVar14;
    iVar15 = FUN_1800add60(local_98,_Dst_00);
    if (iVar15 != 0) {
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
      plVar6 = DAT_1802b2240;
      lVar13 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar13 == 0) {
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
            }
          }
        }
      }
      else {
        iVar9 = *(int *)(lVar13 + 0x40);
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
            }
          }
        }
        if (iVar9 < 5) {
          local_b0 = (undefined8 *)FUN_18008f870(local_48,iVar15);
          if (0xf < (ulonglong)local_b0[3]) {
            local_b0 = (undefined8 *)*local_b0;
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
          local_b8 = 0x1d3;
          FUN_180015b40(&DAT_1802b2230,4,
                        "[%s@%d] Call #LoadModuleData# data interface in loop module, but it returns error, code=%s"
                        ,"CControlDelegate::CopyLoopNodeParam");
          if (0xf < local_30) {
            operator_delete(local_48[0]);
          }
        }
      }
    }
    plVar6 = local_90;
    if (local_90 == (longlong *)0x0) goto LAB_18004194b;
    LOCK();
    plVar1 = local_90 + 1;
    lVar13 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar13 != 1) goto LAB_18004194b;
    (**(code **)*local_90)(local_90);
    LOCK();
    piVar2 = (int *)((longlong)plVar6 + 0xc);
    iVar9 = *piVar2;
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    iVar9 = iVar9 + -1;
  }
  if (iVar9 == 0) {
    (**(code **)(*local_90 + 8))();
  }
LAB_18004194b:
  plVar6 = local_a0;
  if (local_a0 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_a0 + 1;
    lVar13 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar13 == 1) {
      (**(code **)*local_a0)(local_a0);
      LOCK();
      piVar2 = (int *)((longlong)plVar6 + 0xc);
      iVar9 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar9 == 1) {
        (**(code **)(*local_a0 + 8))();
      }
    }
  }
  if (_Dst != (undefined8 *)0x0) {
    operator_delete(_Dst);
  }
  if (_Dst_00 == (undefined8 *)0x0) {
    return iVar15;
  }
  operator_delete(_Dst_00);
  return iVar15;
}


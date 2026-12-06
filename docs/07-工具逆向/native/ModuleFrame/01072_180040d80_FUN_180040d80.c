
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180040d80(undefined8 param_1,undefined4 param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined8 *puVar7;
  char cVar8;
  int iVar9;
  int iVar10;
  undefined8 *_Dst;
  undefined8 *_Dst_00;
  undefined8 *puVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  uint uVar15;
  longlong lVar16;
  longlong lVar17;
  undefined4 uVar18;
  undefined1 auStack_118 [32];
  undefined4 local_f8;
  undefined8 *local_f0;
  longlong local_e8;
  longlong *local_e0;
  longlong local_d8;
  longlong *local_d0;
  longlong local_c0;
  longlong *local_b8;
  undefined8 *local_b0;
  undefined8 *local_a8;
  longlong local_a0;
  longlong *local_98;
  int *local_90;
  int *local_88;
  undefined8 local_80;
  void *local_78 [3];
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_80 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_a8 = (undefined8 *)0x0;
  local_b0 = (undefined8 *)0x0;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_e8,param_2);
  plVar4 = local_e0;
  if (local_e8 == 0) {
    iVar10 = -0x1ffffcfe;
    if (local_e0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_e0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_e0)(local_e0);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        iVar9 = *piVar2;
        UNLOCK();
LAB_180040e43:
        iVar10 = -0x1ffffcfe;
        if (iVar9 == 0) {
          (**(code **)(*local_e0 + 8))();
        }
      }
    }
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010aa90(&DAT_1802b2890,&local_d8,param_3);
    plVar4 = local_d0;
    lVar17 = local_d8;
    if (local_d8 == 0) {
      iVar10 = -0x1ffffcfe;
      if (local_d0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_d0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_d0)(local_d0);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_d0 + 8))();
          }
        }
      }
      plVar4 = local_e0;
      if (local_e0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_e0 + 1;
        lVar17 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar17 == 1) {
          (**(code **)*local_e0)(local_e0);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          iVar9 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          iVar9 = iVar9 + -1;
          goto LAB_180040e43;
        }
      }
    }
    else {
      _Dst = operator_new(0x611a8);
      local_a8 = _Dst;
      _Dst_00 = operator_new(0x61198);
      local_b0 = _Dst_00;
      memset(_Dst,0,0x611a8);
      memset(_Dst_00,0,0x61198);
      if ((DAT_1802b4580 & 1) == 0) {
        DAT_1802b4580 = DAT_1802b4580 | 1;
        DAT_1802b45a0 = 0xf;
        _DAT_1802b4598 = 0;
        DAT_1802b4588._0_1_ = 0;
        FUN_180006300(&DAT_1802b4588,&DAT_18021cf35,0);
        atexit(FUN_180203600);
      }
      uVar15 = DAT_1802b4580;
      puVar11 = &DAT_1802b4588;
      if (0xf < DAT_1802b45a0) {
        puVar11 = (undefined8 *)CONCAT71(DAT_1802b4588._1_7_,(undefined1)DAT_1802b4588);
      }
      _Dst[0xc21b] = puVar11;
      plVar4 = *(longlong **)(local_e8 + 0x128);
      if (plVar4 == (longlong *)0x0) {
        iVar10 = -0x1ffffce8;
      }
      else {
        local_88 = (int *)(local_e8 + 0x140);
        LOCK();
        *local_88 = *local_88 + 1;
        UNLOCK();
        iVar10 = (**(code **)(*plVar4 + 0x28))(plVar4,_Dst);
        LOCK();
        *local_88 = *local_88 + -1;
        UNLOCK();
        lVar17 = local_d8;
        uVar15 = DAT_1802b4580;
      }
      if ((iVar10 == 0) || (iVar10 == -0x1fffffe7)) {
        lVar16 = 0xc22;
        puVar11 = _Dst;
        puVar7 = _Dst_00;
        do {
          puVar14 = puVar7;
          puVar13 = puVar11;
          uVar12 = puVar13[1];
          *puVar14 = *puVar13;
          puVar14[1] = uVar12;
          uVar12 = puVar13[3];
          puVar14[2] = puVar13[2];
          puVar14[3] = uVar12;
          uVar12 = puVar13[5];
          puVar14[4] = puVar13[4];
          puVar14[5] = uVar12;
          uVar12 = puVar13[7];
          puVar14[6] = puVar13[6];
          puVar14[7] = uVar12;
          uVar12 = puVar13[9];
          puVar14[8] = puVar13[8];
          puVar14[9] = uVar12;
          uVar12 = puVar13[0xb];
          puVar14[10] = puVar13[10];
          puVar14[0xb] = uVar12;
          uVar12 = puVar13[0xd];
          puVar14[0xc] = puVar13[0xc];
          puVar14[0xd] = uVar12;
          uVar18 = *(undefined4 *)((longlong)puVar13 + 0x74);
          uVar5 = *(undefined4 *)(puVar13 + 0xf);
          uVar6 = *(undefined4 *)((longlong)puVar13 + 0x7c);
          *(undefined4 *)(puVar14 + 0xe) = *(undefined4 *)(puVar13 + 0xe);
          *(undefined4 *)((longlong)puVar14 + 0x74) = uVar18;
          *(undefined4 *)(puVar14 + 0xf) = uVar5;
          *(undefined4 *)((longlong)puVar14 + 0x7c) = uVar6;
          lVar16 = lVar16 + -1;
          puVar11 = puVar13 + 0x10;
          puVar7 = puVar14 + 0x10;
        } while (lVar16 != 0);
        uVar18 = *(undefined4 *)((longlong)puVar13 + 0x84);
        uVar5 = *(undefined4 *)(puVar13 + 0x11);
        uVar6 = *(undefined4 *)((longlong)puVar13 + 0x8c);
        *(undefined4 *)(puVar14 + 0x10) = *(undefined4 *)(puVar13 + 0x10);
        *(undefined4 *)((longlong)puVar14 + 0x84) = uVar18;
        *(undefined4 *)(puVar14 + 0x11) = uVar5;
        *(undefined4 *)((longlong)puVar14 + 0x8c) = uVar6;
        puVar14[0x12] = puVar13[0x12];
        if ((uVar15 & 1) == 0) {
          DAT_1802b4580 = uVar15 | 1;
          DAT_1802b45a0 = 0xf;
          DAT_1802b4588._0_1_ = 0;
          _DAT_1802b4598 = lVar16;
          FUN_180006300(&DAT_1802b4588,&DAT_18021cf35);
          atexit(FUN_180203600);
        }
        puVar11 = &DAT_1802b4588;
        if (0xf < DAT_1802b45a0) {
          puVar11 = (undefined8 *)CONCAT71(DAT_1802b4588._1_7_,(undefined1)DAT_1802b4588);
        }
        _Dst_00[0xc21b] = puVar11;
        plVar4 = *(longlong **)(lVar17 + 0x128);
        if (plVar4 == (longlong *)0x0) {
          iVar10 = -0x1ffffce8;
        }
        else {
          local_90 = (int *)(lVar17 + 0x140);
          LOCK();
          *local_90 = *local_90 + 1;
          UNLOCK();
          iVar10 = (**(code **)(*plVar4 + 0x30))(plVar4,_Dst_00);
          LOCK();
          *local_90 = *local_90 + -1;
          UNLOCK();
        }
        if (((iVar10 != 0) && (iVar10 != -0x1fffffe7)) && (cVar8 = FUN_18001dbc0(4), cVar8 != '\0'))
        {
          local_f0 = (undefined8 *)FUN_18008f870(local_58,iVar10);
          if (0xf < (ulonglong)local_f0[3]) {
            local_f0 = (undefined8 *)*local_f0;
          }
          uVar12 = FUN_18001db50();
          local_f8 = 0x177;
          FUN_180015b40(uVar12,4,
                        "[%s@%d] Call #LoadModuleData# data interface in user module, but it returns error, code=%s"
                        ,"CControlDelegate::CopyModuleNodeParam");
          if (0xf < local_40) {
            operator_delete(local_58[0]);
          }
        }
        if (_Dst[0xc223] != 0) {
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
          lVar17 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar17 == 0) {
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              lVar17 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)lVar17 == 1) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                iVar9 = *piVar2;
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (iVar9 == 1) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
          }
          else {
            iVar9 = *(int *)(lVar17 + 0x40);
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              lVar17 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)lVar17 == 1) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                iVar3 = *piVar2;
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (iVar3 == 1) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
            if (iVar9 < 1) {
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
              local_f8 = 0x17d;
              FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] Notify saving module data has finished",
                            "CControlDelegate::CopyModuleNodeParam");
            }
          }
          (*(code *)_Dst[0xc223])(_Dst[0xc224]);
        }
      }
      else {
        cVar8 = FUN_18001dbc0(4);
        if (cVar8 != '\0') {
          local_f0 = (undefined8 *)FUN_18008f870(local_78,iVar10);
          if (0xf < (ulonglong)local_f0[3]) {
            local_f0 = (undefined8 *)*local_f0;
          }
          uVar12 = FUN_18001db50();
          local_f8 = 0x16d;
          FUN_180015b40(uVar12,4,
                        "[%s@%d] Call #SaveModuleData# data interface in user module, but it returns error, code=%s"
                        ,"CControlDelegate::CopyModuleNodeParam");
          if (0xf < local_60) {
            operator_delete(local_78[0]);
          }
        }
      }
      plVar4 = local_d0;
      if (local_d0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_d0 + 1;
        lVar17 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar17 == 1) {
          (**(code **)*local_d0)(local_d0);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          iVar9 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar9 == 1) {
            (**(code **)(*local_d0 + 8))();
          }
        }
      }
      plVar4 = local_e0;
      if (local_e0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_e0 + 1;
        lVar17 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar17 == 1) {
          (**(code **)*local_e0)(local_e0);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          iVar9 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar9 == 1) {
            (**(code **)(*local_e0 + 8))();
          }
        }
      }
      if (_Dst != (undefined8 *)0x0) {
        operator_delete(_Dst);
      }
      if (_Dst_00 != (undefined8 *)0x0) {
        operator_delete(_Dst_00);
      }
      if (iVar10 != -0x1ffffcfe) goto LAB_18004167e;
    }
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  uVar18 = FUN_180110c70(&DAT_1802b2890,&local_c0,param_2);
  plVar4 = local_b8;
  if (local_c0 == 0) {
    if (local_b8 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_b8 + 1;
      lVar17 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar17 == 1) {
        (**(code **)*local_b8)(local_b8);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        iVar9 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar9 == 1) {
          (**(code **)(*local_b8 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar18 = FUN_1801115d0(&DAT_1802b2890,&local_a0,param_2);
    plVar4 = local_98;
    if (local_a0 == 0) {
      if (local_98 == (longlong *)0x0) {
        return iVar10;
      }
      LOCK();
      plVar1 = local_98 + 1;
      lVar17 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar17 != 1) {
        return iVar10;
      }
      (**(code **)*local_98)(local_98);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      iVar9 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar9 != 1) {
        return iVar10;
      }
      (**(code **)(*local_98 + 8))();
      return iVar10;
    }
    if (local_98 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_98 + 1;
      lVar17 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar17 == 1) {
        uVar18 = (**(code **)*local_98)(local_98);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        iVar10 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar10 == 1) {
          uVar18 = (**(code **)(*local_98 + 8))();
        }
      }
    }
    iVar10 = FUN_180041d20(uVar18,param_2,param_3);
  }
  else {
    if (local_b8 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_b8 + 1;
      lVar17 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar17 == 1) {
        uVar18 = (**(code **)*local_b8)(local_b8);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        iVar10 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar10 == 1) {
          uVar18 = (**(code **)(*local_b8 + 8))();
        }
      }
    }
    iVar10 = FUN_1800416c0(uVar18,param_2,param_3);
  }
LAB_18004167e:
  if ((iVar10 == 0) || (iVar10 == -0x1fffffe7)) {
    iVar10 = 0;
  }
  return iVar10;
}


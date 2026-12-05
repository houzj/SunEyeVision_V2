
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18005dcb0(undefined8 param_1,undefined4 param_2,undefined8 param_3,int param_4,int *param_5)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  int *_Dst;
  undefined8 uVar6;
  undefined8 *****pppppuVar7;
  undefined8 *puVar8;
  int *piVar9;
  longlong lVar10;
  int iVar11;
  int iVar12;
  longlong lVar13;
  undefined1 auStack_598 [32];
  undefined8 ****local_578;
  undefined8 *local_570;
  int *local_568;
  int local_560;
  int *local_558;
  longlong *local_550;
  longlong local_548;
  longlong *local_540;
  int *local_538;
  longlong local_530;
  longlong *local_528;
  undefined4 local_520;
  longlong local_518;
  longlong *local_510;
  undefined8 local_508;
  undefined8 local_500;
  undefined8 ****local_4f8 [2];
  undefined8 ***local_4e8;
  undefined8 ***local_4e0;
  undefined1 local_4d8;
  undefined7 uStack_4d7;
  undefined8 local_4c8;
  ulonglong local_4c0;
  void *local_4b8;
  ulonglong local_4a0;
  void *local_498 [3];
  ulonglong local_480;
  void *local_478 [3];
  ulonglong local_460;
  void *local_458 [3];
  ulonglong local_440;
  char local_438 [1024];
  ulonglong local_38;
  
  local_500 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_598;
  local_568 = param_5;
  local_558 = param_5;
  lVar13 = 0;
  local_538 = (int *)0x0;
  iVar12 = 0;
  local_520 = 0;
  local_4e0 = (undefined8 ****)0xf;
  local_4e8 = (undefined8 ****)0x0;
  local_4f8[0] = (undefined8 ****)((ulonglong)local_4f8[0] & 0xffffffffffffff00);
  local_560 = param_4;
  local_508 = param_3;
  FUN_180006300(local_4f8,&DAT_18021cf35,0);
  _Dst = operator_new(0x611a8);
  local_538 = _Dst;
  memset(_Dst,0,0x611a8);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_518,param_2);
  plVar2 = local_510;
  iVar11 = iVar12;
  if (local_518 == 0) {
    if (local_510 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_510 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_510)(local_510);
        LOCK();
        piVar9 = (int *)((longlong)plVar2 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*local_510 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_530,param_2);
    plVar2 = local_528;
    if (local_530 == 0) {
      if (local_528 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_528 + 1;
        lVar13 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar13 == 1) {
          (**(code **)*local_528)(local_528);
          LOCK();
          piVar9 = (int *)((longlong)plVar2 + 0xc);
          iVar11 = *piVar9;
          *piVar9 = *piVar9 + -1;
          UNLOCK();
          if (iVar11 == 1) {
            (**(code **)(*local_528 + 8))();
          }
        }
      }
      iVar5 = -0x1fffffff;
      cVar4 = FUN_18001dbc0(4);
      iVar11 = 0;
      if (cVar4 != '\0') {
        uVar6 = FUN_18001db50();
        local_578 = (undefined8 ****)CONCAT44(local_578._4_4_,0x1604);
        FUN_180015b40(uVar6,4,"[%s@%d] Invalid node id","CControlDelegate::ExportNodeData");
        iVar11 = iVar12;
      }
      goto LAB_18005e58a;
    }
    if (local_528 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_528 + 1;
      lVar10 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar10 == 1) {
        (**(code **)*local_528)(local_528);
        LOCK();
        piVar9 = (int *)((longlong)plVar2 + 0xc);
        iVar12 = *piVar9;
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (iVar12 == 1) {
          (**(code **)(*local_528 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_548,param_2);
    if (local_548 == 0) {
      iVar5 = -0x1ffffcde;
    }
    else {
      pppppuVar7 = (undefined8 *****)FUN_18001ec90(local_548,local_498);
      if (local_4f8 != pppppuVar7) {
        if ((undefined8 ****)0xf < local_4e0) {
          operator_delete(local_4f8[0]);
        }
        local_4e0 = (undefined8 ***)0xf;
        local_4e8 = (undefined8 ***)0x0;
        local_4f8[0] = (undefined8 ****)((ulonglong)local_4f8[0] & 0xffffffffffffff00);
        if (pppppuVar7[3] < (undefined8 ****)0x10) {
          if ((longlong)pppppuVar7[2] + 1U != 0) {
            memmove(local_4f8,pppppuVar7,(longlong)pppppuVar7[2] + 1U);
          }
        }
        else {
          local_4f8[0] = *pppppuVar7;
          *pppppuVar7 = (undefined8 ****)0x0;
        }
        local_4e8 = pppppuVar7[2];
        local_4e0 = pppppuVar7[3];
        pppppuVar7[3] = (undefined8 ****)0xf;
        pppppuVar7[2] = (undefined8 ****)0x0;
        *(undefined1 *)pppppuVar7 = 0;
      }
      if (0xf < local_480) {
        operator_delete(local_498[0]);
      }
      iVar5 = FUN_1800a38a0(local_548);
      plVar2 = local_540;
      if ((iVar5 == 0) || (iVar5 == -0x1fffffe7)) {
        if (local_540 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_540 + 1;
          lVar10 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar10 == 1) {
            (**(code **)*local_540)(local_540);
            LOCK();
            piVar9 = (int *)((longlong)plVar2 + 0xc);
            iVar12 = *piVar9;
            *piVar9 = *piVar9 + -1;
            UNLOCK();
            local_550 = local_540;
joined_r0x00018005e400:
            if (iVar12 == 1) {
              (**(code **)(*local_550 + 8))();
            }
          }
        }
LAB_18005e40d:
        if (_Dst == (int *)0x0) {
          iVar11 = -0x1fffffff;
        }
        else {
          iVar11 = *_Dst * 0x504 + 8;
          if (_Dst[0x16122] == 1) {
            iVar11 = *_Dst * 0x504 + 0xc;
            lVar10 = (longlong)_Dst[0x16124];
            if (0 < lVar10) {
              piVar9 = _Dst + 0x1616a;
              do {
                iVar11 = iVar11 + 0x108 + *piVar9;
                piVar9 = piVar9 + 0x46;
                lVar10 = lVar10 + -1;
              } while (lVar10 != 0);
            }
          }
        }
        iVar11 = iVar11 + 0x10;
        if (local_560 < iVar11) {
          iVar5 = -0x1fffffee;
        }
        else {
          local_438[0] = '\0';
          memset(local_438 + 1,0,0x3ff);
          local_578 = local_4f8;
          if ((undefined8 ****)0xf < local_4e0) {
            local_578 = local_4f8[0];
          }
          sprintf_s(local_438,0x400,"[Module(%d, %s)]: ");
          local_4c0 = 0xf;
          local_4c8 = 0;
          local_4d8 = 0;
          if (local_438[0] != '\0') {
            lVar10 = -1;
            do {
              lVar13 = lVar10 + 1;
              lVar3 = lVar10 + 1;
              lVar10 = lVar13;
            } while (local_438[lVar3] != '\0');
          }
          FUN_180006300(&local_4d8,local_438,lVar13);
          local_578 = (undefined8 ****)&local_4d8;
          iVar5 = FUN_18005e5f0();
          if (0xf < local_4c0) {
            operator_delete((void *)CONCAT71(uStack_4d7,local_4d8));
          }
          if (*(code **)(_Dst + 0x18446) != (code *)0x0) {
            (**(code **)(_Dst + 0x18446))(*(undefined8 *)(_Dst + 0x18448));
          }
        }
        goto LAB_18005e58a;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        local_570 = (undefined8 *)FUN_18008f870(local_458,iVar5);
        if (0xf < (ulonglong)local_570[3]) {
          local_570 = (undefined8 *)*local_570;
        }
        uVar6 = FUN_18001db50();
        local_578 = (undefined8 ****)CONCAT44(local_578._4_4_,0x15fd);
        FUN_180015b40(uVar6,4,
                      "[%s@%d] Call #SaveModuleData# interface in group module, but it returns error, code=%s"
                      ,"CControlDelegate::ExportNodeData");
        if (0xf < local_440) {
          operator_delete(local_458[0]);
        }
      }
    }
    plVar2 = local_540;
    if (local_540 == (longlong *)0x0) goto LAB_18005e58a;
    LOCK();
    plVar1 = local_540 + 1;
    lVar13 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar13 != 1) goto LAB_18005e58a;
    (**(code **)*local_540)(local_540);
    LOCK();
    piVar9 = (int *)((longlong)plVar2 + 0xc);
    iVar12 = *piVar9;
    *piVar9 = *piVar9 + -1;
    UNLOCK();
    local_550 = local_540;
  }
  else {
    if (local_510 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_510 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_510)(local_510);
        LOCK();
        piVar9 = (int *)((longlong)plVar2 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*local_510 + 8))();
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010aa90(&DAT_1802b2890,&local_558,param_2);
    piVar9 = local_558;
    if (local_558 == (int *)0x0) {
      iVar5 = -0x1ffffcfe;
    }
    else {
      pppppuVar7 = (undefined8 *****)FUN_18001ec50(local_558);
      if (local_4f8 != pppppuVar7) {
        if ((undefined8 ****)0xf < local_4e0) {
          operator_delete(local_4f8[0]);
        }
        local_4e0 = (undefined8 ***)0xf;
        local_4e8 = (undefined8 ***)0x0;
        local_4f8[0] = (undefined8 ****)((ulonglong)local_4f8[0] & 0xffffffffffffff00);
        if (pppppuVar7[3] < (undefined8 ****)0x10) {
          if ((longlong)pppppuVar7[2] + 1U != 0) {
            memmove(local_4f8,pppppuVar7,(longlong)pppppuVar7[2] + 1U);
          }
        }
        else {
          local_4f8[0] = *pppppuVar7;
          *pppppuVar7 = (undefined8 ****)0x0;
        }
        local_4e8 = pppppuVar7[2];
        local_4e0 = pppppuVar7[3];
        pppppuVar7[3] = (undefined8 ****)0xf;
        pppppuVar7[2] = (undefined8 ****)0x0;
        *(undefined1 *)pppppuVar7 = 0;
      }
      if (0xf < local_4a0) {
        operator_delete(local_4b8);
      }
      if (*(longlong *)(piVar9 + 0x4a) == 0) {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18001db50();
          local_578 = (undefined8 ****)CONCAT44(local_578._4_4_,0x15dc);
          FUN_180015b40(uVar6,4,"[%s@%d] User implemented module is null",
                        "CControlDelegate::ExportNodeData");
        }
        iVar5 = -0x1ffffce8;
      }
      else {
        if (*(longlong *)(_Dst + 0x18436) == 0) {
          puVar8 = (undefined8 *)FUN_18008fc30();
          if (0xf < (ulonglong)puVar8[3]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          *(undefined8 **)(_Dst + 0x18436) = puVar8;
        }
        plVar2 = *(longlong **)(piVar9 + 0x4a);
        if (plVar2 == (longlong *)0x0) {
          iVar5 = -0x1ffffce8;
        }
        else {
          local_538 = piVar9 + 0x50;
          LOCK();
          *local_538 = *local_538 + 1;
          UNLOCK();
          iVar5 = (**(code **)(*plVar2 + 0x28))(plVar2);
          LOCK();
          *local_538 = *local_538 + -1;
          UNLOCK();
        }
        plVar2 = local_550;
        if ((iVar5 == 0) || (iVar5 == -0x1fffffe7)) {
          if (local_550 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_550 + 1;
            lVar10 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar10 == 1) {
              (**(code **)*local_550)(local_550);
              LOCK();
              piVar9 = (int *)((longlong)plVar2 + 0xc);
              iVar12 = *piVar9;
              *piVar9 = *piVar9 + -1;
              UNLOCK();
              goto joined_r0x00018005e400;
            }
          }
          goto LAB_18005e40d;
        }
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          local_570 = (undefined8 *)FUN_18008f870(local_478,iVar5);
          if (0xf < (ulonglong)local_570[3]) {
            local_570 = (undefined8 *)*local_570;
          }
          uVar6 = FUN_18001db50();
          local_578 = (undefined8 ****)CONCAT44(local_578._4_4_,0x15ea);
          FUN_180015b40(uVar6,4,
                        "[%s@%d] Call #SaveModuleData# interface in user module, but it returns error, code=%s"
                        ,"CControlDelegate::ExportNodeData");
          if (0xf < local_460) {
            operator_delete(local_478[0]);
          }
        }
      }
    }
    plVar2 = local_550;
    if (local_550 == (longlong *)0x0) goto LAB_18005e58a;
    LOCK();
    plVar1 = local_550 + 1;
    lVar13 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar13 != 1) goto LAB_18005e58a;
    (**(code **)*local_550)(local_550);
    LOCK();
    piVar9 = (int *)((longlong)plVar2 + 0xc);
    iVar12 = *piVar9;
    *piVar9 = *piVar9 + -1;
    UNLOCK();
  }
  if (iVar12 == 1) {
    (**(code **)(*local_550 + 8))();
  }
LAB_18005e58a:
  piVar9 = local_568;
  if (_Dst != (int *)0x0) {
    operator_delete(_Dst);
  }
  if (piVar9 != (int *)0x0) {
    *piVar9 = iVar11;
  }
  if ((undefined8 ****)0xf < local_4e0) {
    operator_delete(local_4f8[0]);
  }
  return iVar5;
}


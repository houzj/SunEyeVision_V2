
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18006c760(longlong *param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  BOOL BVar7;
  DWORD DVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 local_80;
  undefined8 *local_78;
  undefined8 local_68;
  undefined1 local_60 [24];
  undefined8 local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_68 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  puVar11 = (undefined8 *)0x0;
  BVar7 = ResetEvent(*(HANDLE *)(*param_1 + 0x550));
  if (BVar7 != 0) goto LAB_18006c7c0;
  do {
    GetLastError();
LAB_18006c7c0:
    do {
      DVar8 = WaitForSingleObject(*(HANDLE *)(*param_1 + 0x550),0);
      if (((DVar8 & 0xffffff7f) == 0) || ((DVar8 != 0x102 && (DVar8 = GetLastError(), DVar8 == 0))))
      {
LAB_18006ca6d:
        puVar11 = (undefined8 *)param_1[6];
        for (puVar3 = (undefined8 *)*puVar11; puVar3 != puVar11; puVar3 = (undefined8 *)*puVar3) {
          local_48 = 0;
          FUN_1800e2440(puVar3[2],local_60);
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
        plVar5 = DAT_1802b2240;
        lVar4 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar4 == 0) {
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
        }
        else {
          iVar9 = *(int *)(lVar4 + 0x40);
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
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
            local_88 = 0x1f1a;
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] RunEachProcedureContinuously finish",
                          "CControlDelegate::RunEachProcedureConfinuously::<lambda_f76cb756490287b96ec3a6129350d4f4>::operator ()"
                         );
          }
        }
        return 0;
      }
      LOCK();
      *(int *)(*param_1 + 0x540) = (int)param_1[1];
      UNLOCK();
      BVar7 = ResetEvent(*(HANDLE *)(*param_1 + 0x548));
      if (BVar7 == 0) {
        GetLastError();
      }
      if ((DAT_1802b3b28 & 1) == 0) {
        DAT_1802b3b28 = DAT_1802b3b28 | 1;
        atexit((_func_5014 *)&DAT_180202e90);
      }
      local_78 = (undefined8 *)((ulonglong)local_78 & 0xffffffffffffff00);
      local_80 = 0;
      local_88 = 0;
      iVar9 = FUN_1801285e0();
      if (iVar9 != 0) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          puVar11 = (undefined8 *)FUN_18008f870(local_40,iVar9);
          if (0xf < (ulonglong)puVar11[3]) {
            puVar11 = (undefined8 *)*puVar11;
          }
          uVar10 = FUN_18001db50();
          local_80 = CONCAT44(local_80._4_4_,*(undefined4 *)((longlong)param_1 + 0xc));
          local_88 = 0x1f0c;
          local_78 = puVar11;
          FUN_180015b40(uVar10,4,
                        "[%s@%d] Try to run procedure[%d] failed, continuously run stopped, error code=%s"
                        ,
                        "CControlDelegate::RunEachProcedureConfinuously::<lambda_f76cb756490287b96ec3a6129350d4f4>::operator ()"
                       );
          if (0xf < local_28) {
            operator_delete(local_40[0]);
          }
        }
        goto LAB_18006ca6d;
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
      plVar5 = DAT_1802b2240;
      lVar4 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar4 == 0) {
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
      }
      else {
        iVar9 = *(int *)(lVar4 + 0x40);
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
        if (iVar9 < 2) {
          puVar11 = (undefined8 *)((longlong)puVar11 + 1);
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
          local_80 = CONCAT44(local_80._4_4_,*(undefined4 *)((longlong)param_1 + 0xc));
          local_88 = 0x1f10;
          local_78 = puVar11;
          FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Run procedure[%d] continuously %llu times");
        }
      }
      DVar8 = WaitForSingleObject(*(HANDLE *)(*param_1 + 0x548),0xffffffff);
    } while (((DVar8 == 0) || (DVar8 == 0x80)) || (DVar8 == 0x102));
  } while( true );
}


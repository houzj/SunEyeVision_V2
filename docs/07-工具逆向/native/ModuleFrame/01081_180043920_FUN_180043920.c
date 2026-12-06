
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180043920(undefined8 param_1,int param_2,undefined8 *param_3,uint *param_4)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  longlong *plVar4;
  char cVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  uint uVar9;
  longlong lVar10;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined1 *local_80;
  uint local_78;
  longlong local_68;
  longlong *local_60;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  uVar6 = FUN_180058190();
  if ((int)uVar6 != 0) {
    return uVar6;
  }
  local_38 = 0xf;
  local_40 = 0;
  local_50 = (undefined1)uVar6;
  FUN_180006300(&local_50,&DAT_18021cf35,0);
  if (param_3 != (undefined8 *)0x0) {
    pcVar3 = (char *)*param_3;
    if (*pcVar3 == '\0') {
      lVar10 = 0;
    }
    else {
      lVar10 = -1;
      do {
        lVar10 = lVar10 + 1;
      } while (pcVar3[lVar10] != '\0');
    }
    FUN_180006300(&local_50,pcVar3,lVar10);
  }
  if (param_2 != 10999) {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180108f30(&DAT_1802b2890,&local_68,param_2);
    if (local_68 == 0) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        local_80 = (undefined1 *)CONCAT44(local_80._4_4_,param_2);
        local_88 = 0x3ce;
        FUN_180015b40(uVar7,4,
                      "[%s@%d] Try to run procedure once, but did not find the procedure, id=%d",
                      "CControlDelegate::RunProcedureOnceEx");
      }
      plVar4 = local_60;
      if (local_60 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_60 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_60)(local_60);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_60 + 8))();
          }
        }
      }
      uVar6 = 0xe0000316;
      goto LAB_180043b57;
    }
    if (DAT_1802b229e == '\0') {
      uVar9 = *(int *)(local_68 + 0xe0) + 1;
    }
    else {
      uVar9 = 0;
    }
    if (param_4 != (uint *)0x0) {
      *param_4 = uVar9;
    }
    cVar5 = FUN_18001dbc0(2);
    if (cVar5 != '\0') {
      puVar8 = &local_50;
      if (0xf < local_38) {
        puVar8 = (undefined1 *)CONCAT71(uStack_4f,local_50);
      }
      uVar7 = FUN_18001db50();
      local_88 = 0x3d8;
      local_80 = puVar8;
      local_78 = uVar9;
      FUN_180015b40(uVar7,2,"[%s@%d] Trigger cmd: %s, execute count: %u",
                    "CControlDelegate::RunProcedureOnceEx");
    }
    plVar4 = local_60;
    if (local_60 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_60 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_60)(local_60);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_60 + 8))();
        }
      }
    }
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  local_78 = local_78 & 0xffffff00;
  local_80 = (undefined1 *)0x0;
  local_88 = 0;
  uVar9 = FUN_1801285e0();
  uVar6 = (ulonglong)uVar9;
LAB_180043b57:
  if (0xf < local_38) {
    operator_delete((void *)CONCAT71(uStack_4f,local_50));
  }
  return uVar6;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_18012d620(undefined8 param_1,undefined4 param_2,undefined8 *param_3,uint param_4,
                      char *param_5)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  longlong lVar8;
  longlong lVar9;
  char *pcVar10;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined4 local_90;
  undefined8 local_88;
  longlong local_78;
  longlong *local_70;
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  uVar7 = (ulonglong)param_4;
  if (((param_3 == (undefined8 *)0x0) || (param_5 == (char *)0x0)) || ((int)param_4 < 1)) {
    lVar9 = 0xe0000001;
  }
  else {
    uVar6 = FUN_18008e6f0();
    FUN_18010ab20(uVar6,&local_78,param_2);
    if (local_78 == 0) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar6 = FUN_18001db50();
        local_98 = 0xf39;
        local_90 = param_2;
        FUN_180015b40(uVar6,4,"[%s@%d] Can not find any module match id=%d",
                      "CUserModuleDelegate::GetInputState");
      }
      lVar9 = 0xe0000302;
    }
    else {
      lVar9 = 0;
      if (0 < (int)param_4) {
        pcVar10 = param_5 + 0x80;
        do {
          sprintf_s(param_5,0x80,"%s");
          pcVar3 = (char *)*param_3;
          local_48 = 0xf;
          local_50 = 0;
          local_60 = 0;
          lVar8 = lVar9;
          if (*pcVar3 != '\0') {
            lVar8 = -1;
            do {
              lVar8 = lVar8 + 1;
            } while (pcVar3[lVar8] != '\0');
          }
          FUN_180006300(&local_60,pcVar3,lVar8);
          cVar5 = FUN_18001fc30(local_78,&local_60);
          *pcVar10 = cVar5 != '\0';
          if (0xf < local_48) {
            operator_delete((void *)CONCAT71(uStack_5f,local_60));
          }
          cVar5 = FUN_18001dbc0(1);
          if (cVar5 != '\0') {
            uVar6 = FUN_18001db50();
            local_88 = *param_3;
            local_98 = 0xf42;
            local_90 = param_2;
            FUN_180015b40(uVar6,1,"[%s@%d] [%d, %s] user has set value",
                          "CUserModuleDelegate::GetInputState");
          }
          param_5 = param_5 + 0x90;
          pcVar10 = pcVar10 + 0x90;
          param_3 = param_3 + 1;
          uVar7 = uVar7 - 1;
        } while (uVar7 != 0);
      }
    }
    plVar4 = local_70;
    if (local_70 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_70 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_70)(local_70);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_70 + 8))();
        }
      }
    }
  }
  return lVar9;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180122880(undefined8 param_1,int *param_2,char *param_3,undefined4 param_4,char *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  longlong local_c8;
  longlong *local_c0;
  longlong local_b8;
  longlong *local_b0;
  undefined1 local_a8 [16];
  undefined8 local_98;
  undefined8 local_90;
  undefined8 local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  if (((param_2 == (int *)0x0) || (param_3 == (char *)0x0)) || (param_5 == (char *)0x0)) {
    uVar6 = 0xe0000001;
  }
  else {
    iVar4 = *param_2;
    uVar7 = *(undefined8 *)(param_2 + 2);
    if (iVar4 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        local_d8 = 0x5df;
        FUN_180015b40(uVar7,4,"[%s@%d] Invalid output handle, can not find any module from it",
                      "CUserModuleDelegate::SetString");
      }
      uVar6 = 0xe0000006;
    }
    else {
      local_48 = 0xf;
      lVar9 = 0;
      local_50 = 0;
      local_60 = 0;
      lVar8 = lVar9;
      if (*param_5 != '\0') {
        lVar8 = -1;
        do {
          lVar8 = lVar8 + 1;
        } while (param_5[lVar8] != '\0');
      }
      FUN_180006300(&local_60,param_5,lVar8);
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      if (*param_3 != '\0') {
        lVar9 = -1;
        do {
          lVar9 = lVar9 + 1;
        } while (param_3[lVar9] != '\0');
      }
      FUN_180006300(&local_80,param_3,lVar9);
      uVar7 = FUN_18008e7e0(uVar7);
      FUN_1800cb190(uVar7,&local_c8,iVar4);
      plVar3 = local_c0;
      if (local_c8 == 0) {
        if (local_c0 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_c0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_c0)(local_c0);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_c0 + 8))();
            }
          }
        }
        uVar6 = 0xe0000003;
      }
      else {
        FUN_1800f75f0(local_c8,&local_b8,&local_80);
        if (local_b8 == 0) {
          if (local_b0 != (longlong *)0x0) {
            LOCK();
            plVar3 = local_b0 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*local_b0)(local_b0);
              LOCK();
              piVar2 = (int *)((longlong)local_b0 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_b0 + 8))(local_b0);
              }
            }
          }
          uVar6 = 0xe0000003;
        }
        else {
          local_90 = 0xf;
          local_98 = 0;
          local_a8[0] = 0;
          FUN_180006470(local_a8,&local_60,0,0xffffffffffffffff);
          uVar6 = FUN_18000ffe0(local_b8,param_4,local_a8);
          if (local_b0 != (longlong *)0x0) {
            LOCK();
            plVar3 = local_b0 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*local_b0)(local_b0);
              LOCK();
              piVar2 = (int *)((longlong)local_b0 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_b0 + 8))(local_b0);
              }
            }
          }
        }
        plVar3 = local_c0;
        if (local_c0 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_c0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_c0)(local_c0);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_c0 + 8))();
            }
          }
        }
      }
      if (0xf < local_68) {
        operator_delete((void *)CONCAT71(uStack_7f,local_80));
      }
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      if (0xf < local_48) {
        operator_delete((void *)CONCAT71(uStack_5f,local_60));
      }
    }
  }
  return uVar6;
}


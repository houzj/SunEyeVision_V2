
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180098c00(longlong param_1,ulonglong param_2,longlong ****param_3,ulonglong param_4,
             longlong ****param_5,longlong ****param_6,undefined8 param_7,undefined8 param_8,
             longlong ****param_9,char param_10)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined4 uVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong lVar10;
  longlong ****pppplVar11;
  longlong ****pppplVar12;
  undefined1 auStack_158 [32];
  longlong ***local_138;
  longlong ***local_130;
  longlong ***local_128;
  longlong ***local_120;
  uint local_118 [2];
  uint local_110;
  longlong local_108;
  longlong *local_100;
  longlong ***local_f8;
  undefined8 local_f0;
  undefined *local_e8;
  char local_d8 [128];
  ulonglong local_58;
  
  local_f0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  local_110 = (uint)param_4;
  local_118[0] = (uint)param_2;
  lVar10 = 0;
  local_f8 = (longlong ***)0x0;
  pppplVar11 = param_3;
  if ((longlong ***)0xf < param_3[3]) {
    pppplVar11 = (longlong ****)*param_3;
  }
  if ((DAT_1802b4358 & 1) == 0) {
    DAT_1802b4358 = DAT_1802b4358 | 1;
    FUN_18008f1a0();
    atexit(thunk_FUN_18008f260);
    param_2 = (ulonglong)local_118[0];
    param_4 = (ulonglong)local_110;
  }
  if ((int)param_2 != -1) {
    local_120 = (longlong ***)&local_f8;
    local_128 = (longlong ***)param_9;
    local_130 = (longlong ***)param_6;
    local_138 = (longlong ***)param_5;
    iVar6 = FUN_1800ef1c0(&DAT_1802b4360,param_2,pppplVar11,param_4);
    pppplVar11 = (longlong ****)local_f8;
    if (iVar6 == 0) goto LAB_180098d27;
  }
  cVar5 = FUN_18001dbc0(4);
  pppplVar11 = param_5;
  if (cVar5 != '\0') {
    pppplVar12 = param_3;
    if ((longlong ***)0xf < param_3[3]) {
      pppplVar12 = (longlong ****)*param_3;
    }
    uVar9 = FUN_18001db50();
    local_120 = (longlong ***)param_6;
    local_130 = (longlong ***)CONCAT44(local_130._4_4_,local_118[0]);
    local_138 = (longlong ***)CONCAT44(local_138._4_4_,0x4a9);
    local_128 = (longlong ***)pppplVar12;
    FUN_180015b40(uVar9,4,
                  "[%s@%d] GetSafePointerResultCache fail, module[%d], param name[%s], data len[%d]"
                  ,"CGlobalVarBindingHandler::SetGlobalVarImage");
  }
LAB_180098d27:
  if (param_10 != '\0') {
    lVar8 = FUN_18009aab0(param_1 + 0x18,local_118);
    lVar8 = FUN_180007510(*(undefined8 *)(lVar8 + 0x18));
    FUN_18003fca0(lVar8);
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 1;
    pppplVar12 = *(longlong *****)(lVar8 + 0x18);
    if (pppplVar12 == DAT_1802b15e8) {
      FUN_180001ac0(lVar8 + 0x18);
    }
    else if (pppplVar12 != param_3) {
      FUN_180006470(pppplVar12,param_3,0,0xffffffffffffffff);
    }
    local_d8[0] = '\0';
    memset(local_d8 + 1,0,0x7f);
    local_130 = (longlong ***)param_9;
    local_138 = (longlong ***)pppplVar11;
    FUN_18009af70(local_d8,0x80,"%d_%p_%s",param_6);
    uVar9 = FUN_18000de60(lVar8 + 0x28);
    if (local_d8[0] != '\0') {
      lVar8 = -1;
      do {
        lVar10 = lVar8 + 1;
        lVar3 = lVar8 + 1;
        lVar8 = lVar10;
      } while (local_d8[lVar3] != '\0');
    }
    FUN_180006300(uVar9,local_d8,lVar10);
  }
  local_e8 = &DAT_1802b2208;
  FUN_1801e5810(&DAT_1802b2208);
  if ((DAT_1802b3b48 & 1) == 0) {
    DAT_1802b3b48 = DAT_1802b3b48 | 1;
    FUN_1800c92a0(&DAT_1802b3b50);
    atexit((_func_5014 *)&LAB_180202f20);
  }
  if (pppplVar11 == (longlong ****)0x0) {
    uVar7 = 0xe0000001;
  }
  else {
    FUN_1800cb190(&DAT_1802b3b50,&local_108,local_118[0]);
    plVar4 = local_100;
    if (local_108 == 0) {
      if (local_100 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_100 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_100)(local_100);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_100 + 8))();
          }
        }
      }
      uVar7 = 0xe0000003;
    }
    else {
      local_120 = (longlong ***)param_9;
      local_138 = (longlong ***)param_6;
      uVar7 = FUN_1800f4d30(local_108,param_3,local_110,pppplVar11);
      plVar4 = local_100;
      if (local_100 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_100 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_100)(local_100);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_100 + 8))();
          }
        }
      }
    }
  }
  FUN_1801e5770(&DAT_1802b2208);
  return uVar7;
}


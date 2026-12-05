
void FUN_180082d00(longlong param_1,undefined8 param_2,longlong param_3)

{
  longlong *plVar1;
  bool bVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong local_88 [3];
  longlong *local_70;
  longlong local_68;
  longlong local_60;
  longlong local_58 [3];
  longlong *local_40;
  
  lVar5 = 0;
  lVar4 = 2;
  lVar7 = lVar5;
  if (2 < param_3) {
    do {
      plVar6 = (longlong *)(lVar4 * 0x30 + param_1);
      lVar5 = plVar6[-6];
      local_70 = (longlong *)0x0;
      plVar1 = (longlong *)plVar6[-1];
      if (plVar1 == (longlong *)0x0) {
        local_70 = (longlong *)0x0;
      }
      else {
        if (plVar1 == plVar6 + -4) {
          plVar3 = local_88;
        }
        else {
          plVar3 = (longlong *)0x0;
        }
        local_70 = (longlong *)(**(code **)*plVar1)(plVar1,plVar3);
      }
      local_68 = *plVar6;
      local_60 = plVar6[1];
      local_40 = (longlong *)0x0;
      plVar1 = (longlong *)plVar6[5];
      if (plVar1 == (longlong *)0x0) {
        local_40 = (longlong *)0x0;
      }
      else {
        if (plVar1 == plVar6 + 2) {
          plVar6 = local_58;
        }
        else {
          plVar6 = (longlong *)0x0;
        }
        local_40 = (longlong *)(**(code **)*plVar1)(plVar1,plVar6);
      }
      bVar2 = lVar5 < local_68;
      if (local_40 != (longlong *)0x0) {
        (**(code **)(*local_40 + 0x20))(local_40,local_40 != local_58);
        local_40 = (longlong *)0x0;
      }
      if (local_70 != (longlong *)0x0) {
        (**(code **)(*local_70 + 0x20))
                  (local_70,CONCAT71((int7)((ulonglong)local_88 >> 8),local_70 != local_88));
      }
      lVar5 = lVar4;
      if (bVar2) {
        lVar5 = lVar4 + -1;
      }
      FUN_1800808f0(lVar7 * 0x30 + param_1);
      lVar4 = lVar5 * 2 + 2;
      lVar7 = lVar5;
    } while (lVar4 < param_3);
  }
  if (lVar4 == param_3) {
    FUN_1800808f0(lVar5 * 0x30 + param_1,param_1 + -0x30 + param_3 * 0x30);
    lVar5 = param_3 + -1;
  }
  FUN_1800827c0(param_1,lVar5);
  return;
}


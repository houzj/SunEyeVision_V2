
void FUN_1800827c0(longlong param_1,longlong param_2,undefined8 param_3,longlong *param_4)

{
  longlong lVar1;
  longlong *plVar2;
  bool bVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong local_90 [3];
  longlong *local_78;
  longlong local_70;
  longlong local_68;
  longlong local_60 [3];
  longlong *local_48;
  
  if (0 < param_2) {
    do {
      lVar6 = (param_2 + -1) / 2;
      lVar1 = *param_4;
      local_78 = (longlong *)0x0;
      plVar2 = (longlong *)param_4[5];
      if (plVar2 == (longlong *)0x0) {
        local_78 = (longlong *)0x0;
      }
      else {
        if (plVar2 == param_4 + 2) {
          plVar5 = local_90;
        }
        else {
          plVar5 = (longlong *)0x0;
        }
        local_78 = (longlong *)(**(code **)*plVar2)(plVar2,plVar5);
      }
      plVar5 = (longlong *)(lVar6 * 0x30 + param_1);
      local_70 = *plVar5;
      local_68 = plVar5[1];
      local_48 = (longlong *)0x0;
      plVar2 = (longlong *)plVar5[5];
      if (plVar2 == (longlong *)0x0) {
        local_48 = (longlong *)0x0;
      }
      else {
        if (plVar2 == plVar5 + 2) {
          plVar4 = local_60;
        }
        else {
          plVar4 = (longlong *)0x0;
        }
        local_48 = (longlong *)(**(code **)*plVar2)(plVar2,plVar4);
      }
      bVar3 = local_70 <= lVar1;
      if (local_48 != (longlong *)0x0) {
        (**(code **)(*local_48 + 0x20))(local_48,local_48 != local_60);
        local_48 = (longlong *)0x0;
      }
      if (local_78 != (longlong *)0x0) {
        (**(code **)(*local_78 + 0x20))
                  (local_78,CONCAT71((int7)((ulonglong)local_90 >> 8),local_78 != local_90));
      }
      if (bVar3) break;
      FUN_1800808f0(param_2 * 0x30 + param_1,plVar5);
      param_2 = lVar6;
    } while (0 < lVar6);
  }
  FUN_1800808f0(param_2 * 0x30 + param_1,param_4);
  return;
}


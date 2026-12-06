
longlong FUN_180023830(longlong param_1,longlong param_2,longlong param_3)

{
  code *pcVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong local_58;
  undefined8 local_50;
  longlong *local_48;
  longlong *local_40;
  longlong *local_38;
  
  local_50 = 0xfffffffffffffffe;
  plVar7 = (longlong *)0x0;
  local_48 = (longlong *)0x0;
  local_38 = (longlong *)0x0;
  local_40 = (longlong *)0x0;
  plVar6 = plVar7;
  plVar8 = plVar7;
  do {
    if (param_2 == -2) {
      plVar6 = (longlong *)((longlong)local_40 - (longlong)plVar8 >> 3);
      local_58 = -2;
      if (plVar6 != (longlong *)0x0) {
        do {
          FUN_1800214a0(param_1 + 0x18,plVar8[(longlong)plVar7] + 1,
                        *(longlong *)(param_1 + 0x368) * (longlong)plVar7 + param_3);
          plVar7 = (longlong *)((longlong)plVar7 + 1);
        } while (plVar7 < plVar6);
      }
      lVar2 = *(longlong *)(param_1 + 0x368);
      if (plVar8 != (longlong *)0x0) {
        operator_delete(plVar8);
      }
      return lVar2 * (longlong)plVar6;
    }
    local_58 = param_2;
    if ((&local_58 < local_40) && (plVar8 <= &local_58)) {
      lVar2 = (longlong)&local_58 - (longlong)plVar8;
      if ((local_40 == plVar6) && ((longlong)plVar6 - (longlong)local_40 >> 3 == 0)) {
        lVar4 = (longlong)local_40 - (longlong)plVar8 >> 3;
        if (lVar4 == 0x1fffffffffffffff) {
          std::_Xlength_error("vector<T> too long");
          pcVar1 = (code *)swi(3);
          lVar2 = (*pcVar1)();
          return lVar2;
        }
        plVar5 = (longlong *)(lVar4 + 1);
        uVar3 = (longlong)plVar6 - (longlong)plVar8 >> 3;
        plVar6 = plVar7;
        if (uVar3 <= 0x1fffffffffffffff - (uVar3 >> 1)) {
          plVar6 = (longlong *)(uVar3 + (uVar3 >> 1));
        }
        if (plVar6 < plVar5) {
          plVar6 = plVar5;
        }
        FUN_1800365c0(&local_48,plVar6);
        plVar6 = local_38;
        plVar8 = local_48;
      }
      if (local_40 != (longlong *)0x0) {
        *local_40 = plVar8[lVar2 >> 3];
      }
    }
    else {
      if ((local_40 == plVar6) && ((longlong)plVar6 - (longlong)local_40 >> 3 == 0)) {
        lVar2 = (longlong)local_40 - (longlong)plVar8 >> 3;
        if (lVar2 == 0x1fffffffffffffff) {
          std::_Xlength_error("vector<T> too long");
          pcVar1 = (code *)swi(3);
          lVar2 = (*pcVar1)();
          return lVar2;
        }
        plVar5 = (longlong *)(lVar2 + 1);
        uVar3 = (longlong)plVar6 - (longlong)plVar8 >> 3;
        plVar6 = plVar7;
        if (uVar3 <= 0x1fffffffffffffff - (uVar3 >> 1)) {
          plVar6 = (longlong *)(uVar3 + (uVar3 >> 1));
        }
        if (plVar6 < plVar5) {
          plVar6 = plVar5;
        }
        FUN_1800365c0(&local_48,plVar6);
        plVar6 = local_38;
        plVar8 = local_48;
      }
      if (local_40 != (longlong *)0x0) {
        *local_40 = param_2;
      }
    }
    local_40 = local_40 + 1;
    param_2 = (longlong)*(int *)(*(longlong *)(param_1 + 0x378) + param_2 * 4);
  } while( true );
}


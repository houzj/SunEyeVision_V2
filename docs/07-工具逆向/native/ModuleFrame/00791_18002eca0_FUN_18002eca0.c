
void FUN_18002eca0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  longlong lVar2;
  code *pcVar3;
  ulonglong uVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong local_70;
  ulonglong local_68;
  longlong *local_50;
  longlong *plStack_48;
  undefined8 local_40;
  
  uVar4 = (*(longlong *)(param_1 + 0x678) - *(longlong *)(param_1 + 0x670)) / 0x220;
  plVar1 = (longlong *)(param_1 + 0x688);
  FUN_180038d90(*plVar1,*(undefined8 *)(param_1 + 0x690),param_3,param_4,0xfffffffffffffffe);
  *(longlong *)(param_1 + 0x690) = *plVar1;
  if ((ulonglong)((*(longlong *)(param_1 + 0x698) - *plVar1) / 0x38) < uVar4) {
    if (0x492492492492492 < uVar4) {
      std::_Xlength_error("vector<T> too long");
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
    FUN_180036230(plVar1,uVar4);
  }
  uVar10 = 0;
  if (uVar4 != 0) {
    do {
      local_50 = (longlong *)0x0;
      plStack_48 = (longlong *)0x0;
      local_40 = 0;
      local_70 = param_1;
      local_68 = uVar10;
      FUN_180030500(&local_70);
      FUN_180034430(plVar1,&local_70);
      plVar7 = plStack_48;
      plVar6 = local_50;
      plVar5 = local_50;
      if (local_50 != (longlong *)0x0) {
        for (; plVar5 != plVar7; plVar5 = plVar5 + 3) {
          lVar9 = *plVar5;
          if (lVar9 != 0) {
            lVar2 = plVar5[1];
            if (lVar9 != lVar2) {
              puVar8 = (undefined8 *)(lVar9 + 0x38);
              do {
                if ((void *)puVar8[-2] != (void *)0x0) {
                  operator_delete((void *)puVar8[-2]);
                  puVar8[-2] = 0;
                  puVar8[-1] = 0;
                  *puVar8 = 0;
                }
                if ((void *)puVar8[-5] != (void *)0x0) {
                  operator_delete((void *)puVar8[-5]);
                  puVar8[-5] = 0;
                  puVar8[-4] = 0;
                  puVar8[-3] = 0;
                }
                lVar9 = lVar9 + 0x40;
                puVar8 = puVar8 + 8;
              } while (lVar9 != lVar2);
            }
            operator_delete((void *)*plVar5);
            *plVar5 = 0;
            plVar5[1] = 0;
            plVar5[2] = 0;
          }
        }
        operator_delete(plVar6);
      }
      uVar10 = uVar10 + 1;
    } while (uVar10 < uVar4);
  }
  return;
}


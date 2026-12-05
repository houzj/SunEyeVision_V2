
undefined8 FUN_1800cdc30(uint param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  uint uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong lVar8;
  undefined8 uVar9;
  
  uVar9 = 0xfffffffffffffffe;
  puVar4 = (undefined8 *)*param_2;
  puVar5 = (undefined8 *)*puVar4;
  do {
    if (puVar5 == puVar4) {
      return 0;
    }
    plVar6 = (longlong *)puVar5[3];
    lVar8 = puVar5[2];
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar6 + 1) = (int)plVar6[1] + 1;
      UNLOCK();
    }
    lVar7 = *(longlong *)(lVar8 + 0x28);
    if (lVar7 == 0) {
      lVar7 = *(longlong *)(DAT_1802b2080 + 0x28);
    }
    uVar3 = *(uint *)(lVar7 + 0x24);
    if (uVar3 == param_1) {
      lVar7 = *param_3;
      lVar8 = FUN_1800d1970(uVar3,lVar7,*(undefined8 *)(lVar7 + 8),puVar5 + 2,uVar9,lVar8,plVar6);
      if (param_3[1] == 0x3fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
LAB_1800cdd3e:
        if (plVar6 == (longlong *)0x0) {
          return 0;
        }
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 != 0) {
          return 0;
        }
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 != 0) {
          return 0;
        }
        (**(code **)(*plVar6 + 8))(plVar6);
        return 0;
      }
      param_3[1] = param_3[1] + 1;
      *(longlong *)(lVar7 + 8) = lVar8;
      **(longlong **)(lVar8 + 8) = lVar8;
    }
    else if ((uVar3 < param_1) && (param_1 - uVar3 < 0x28)) goto LAB_1800cdd3e;
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
    puVar5 = (undefined8 *)*puVar5;
  } while( true );
}


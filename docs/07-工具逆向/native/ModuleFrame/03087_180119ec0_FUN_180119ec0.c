
undefined8 FUN_180119ec0(longlong param_1,int param_2,longlong *param_3,uint param_4)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined8 **ppuVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined4 uVar12;
  undefined8 *local_res8;
  undefined8 *local_58;
  undefined8 local_50;
  longlong local_48;
  longlong *local_40;
  undefined8 local_38;
  undefined8 uStack_30;
  
  local_50 = 0xfffffffffffffffe;
  local_38 = 0;
  uStack_30 = 0;
  puVar4 = *(undefined8 **)(param_1 + 0xf0);
  cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar5 = puVar4;
  puVar11 = (undefined8 *)puVar4[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar11 + 4) < param_2) {
      puVar10 = (undefined8 *)puVar11[2];
      puVar11 = puVar5;
    }
    else {
      puVar10 = (undefined8 *)*puVar11;
    }
    puVar5 = puVar11;
    puVar11 = puVar10;
    cVar3 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar5 == puVar4) || (param_2 < *(int *)(puVar5 + 4))) {
    local_58 = puVar4;
    ppuVar8 = &local_58;
  }
  else {
    ppuVar8 = &local_res8;
    local_res8 = puVar5;
  }
  if (*ppuVar8 != *(undefined8 **)(param_1 + 0xf0)) {
    puVar4 = *(undefined8 **)(*ppuVar8)[5];
    for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
      if ((*(uint *)(puVar5 + 2) & param_4) != 0) {
        uVar12 = FUN_18010aa90(param_1,&local_48,*(undefined4 *)((longlong)puVar5 + 0x14));
        if (local_48 != 0) {
          lVar6 = *param_3;
          lVar9 = FUN_18001f260(uVar12,lVar6,*(undefined8 *)(lVar6 + 8),&local_48);
          if (param_3[1] == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            return 0;
          }
          param_3[1] = param_3[1] + 1;
          *(longlong *)(lVar6 + 8) = lVar9;
          **(longlong **)(lVar9 + 8) = lVar9;
        }
        plVar7 = local_40;
        if (local_40 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_40 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_40)(local_40);
            LOCK();
            piVar2 = (int *)((longlong)plVar7 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_40 + 8))();
            }
          }
        }
      }
    }
  }
  return 0;
}


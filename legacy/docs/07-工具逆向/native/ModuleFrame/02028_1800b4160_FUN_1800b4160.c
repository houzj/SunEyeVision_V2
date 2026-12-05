
undefined8 FUN_1800b4160(longlong *param_1,undefined8 param_2,longlong param_3)

{
  char cVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  bool bVar5;
  longlong *plVar6;
  int iVar7;
  longlong *plVar8;
  undefined8 uVar9;
  longlong local_res8;
  
  iVar7 = _Mtx_lock(param_1 + 3);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  plVar2 = (longlong *)*param_1;
  bVar5 = false;
  plVar8 = (longlong *)*plVar2;
  if (plVar8 != plVar2) {
    do {
      for (puVar3 = *(undefined8 **)plVar8[5]; puVar3 != (undefined8 *)plVar8[5];
          puVar3 = (undefined8 *)*puVar3) {
        if (puVar3[2] == param_3) {
          *(undefined1 *)(puVar3 + 4) = 0;
          bVar5 = true;
          break;
        }
      }
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar4 + 0x19);
          plVar8 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar4 + 0x19);
            plVar8 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar1 = *(char *)(plVar8[1] + 0x19);
          plVar6 = (longlong *)plVar8[1];
          plVar4 = plVar8;
          while ((plVar8 = plVar6, cVar1 == '\0' && (plVar4 == (longlong *)plVar8[2]))) {
            cVar1 = *(char *)(plVar8[1] + 0x19);
            plVar6 = (longlong *)plVar8[1];
            plVar4 = plVar8;
          }
        }
      }
    } while (plVar8 != plVar2);
    if (bVar5) {
      local_res8 = param_3;
      FUN_1800b1190(param_1 + 4,&local_res8);
      uVar9 = 0;
      goto LAB_1800b423c;
    }
  }
  uVar9 = 0xe0000004;
LAB_1800b423c:
  iVar7 = _Mtx_unlock(param_1 + 3);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return uVar9;
}


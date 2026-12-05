
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18007c7f0(undefined8 param_1)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 local_res8;
  undefined *local_res10;
  undefined1 local_20 [24];
  
  local_res10 = &DAT_1802b21b0;
  local_res8 = param_1;
  iVar3 = _Mtx_lock(&DAT_1802b21b0);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  local_res8._0_4_ = 75000;
  puVar1 = (undefined8 *)DAT_1802b21b8[1];
  do {
    iVar3 = (int)local_res8;
    cVar2 = *(char *)((longlong)puVar1 + 0x19);
    puVar7 = puVar1;
    puVar6 = DAT_1802b21b8;
    puVar9 = DAT_1802b21b8;
    while (puVar5 = puVar7, cVar2 == '\0') {
      if (*(int *)((longlong)puVar5 + 0x1c) < (int)local_res8) {
        puVar7 = (undefined8 *)puVar5[2];
        puVar5 = puVar6;
      }
      else {
        if ((*(char *)((longlong)puVar9 + 0x19) != '\0') &&
           ((int)local_res8 < *(int *)((longlong)puVar5 + 0x1c))) {
          puVar9 = puVar5;
        }
        puVar7 = (undefined8 *)*puVar5;
      }
      cVar2 = *(char *)((longlong)puVar7 + 0x19);
      puVar6 = puVar5;
    }
    puVar7 = puVar1;
    if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
      puVar7 = (undefined8 *)*puVar9;
    }
    cVar2 = *(char *)((longlong)puVar7 + 0x19);
    while (cVar2 == '\0') {
      if ((int)local_res8 < *(int *)((longlong)puVar7 + 0x1c)) {
        puVar5 = (undefined8 *)*puVar7;
        puVar9 = puVar7;
      }
      else {
        puVar5 = (undefined8 *)puVar7[2];
      }
      puVar7 = puVar5;
      cVar2 = *(char *)((longlong)puVar5 + 0x19);
    }
    lVar8 = 0;
    if (puVar6 == puVar9) {
LAB_18007c92c:
      FUN_180071bb0(&DAT_1802b21b8,local_20,0,&local_res8,DAT_1802b2205);
      if (iVar3 != -1) goto LAB_18007c9f1;
      break;
    }
    do {
      lVar8 = lVar8 + 1;
      if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
        puVar7 = (undefined8 *)puVar6[2];
        if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
          cVar2 = *(char *)((longlong)*puVar7 + 0x19);
          puVar6 = puVar7;
          puVar7 = (undefined8 *)*puVar7;
          while (cVar2 == '\0') {
            cVar2 = *(char *)((longlong)*puVar7 + 0x19);
            puVar6 = puVar7;
            puVar7 = (undefined8 *)*puVar7;
          }
        }
        else {
          cVar2 = *(char *)((longlong)puVar6[1] + 0x19);
          puVar5 = (undefined8 *)puVar6[1];
          puVar7 = puVar6;
          while ((puVar6 = puVar5, cVar2 == '\0' && (puVar7 == (undefined8 *)puVar6[2]))) {
            cVar2 = *(char *)((longlong)puVar6[1] + 0x19);
            puVar5 = (undefined8 *)puVar6[1];
            puVar7 = puVar6;
          }
        }
      }
    } while (puVar6 != puVar9);
    if (lVar8 == 0) goto LAB_18007c92c;
    local_res8._0_4_ = (int)local_res8 + 1;
    iVar3 = -1;
  } while ((int)local_res8 < 0x13881);
  cVar2 = FUN_18001dbc0(4);
  if (cVar2 != '\0') {
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      _DAT_1802b2230 = 1;
      DAT_1802b2238 = 0;
      DAT_1802b2240 = 0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      _DAT_1802b2270 = 0;
      atexit(thunk_FUN_18001da80);
    }
    FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Can not find any available id for virtual module",
                  "CCustomOutputHandler::GenerateVirtualModuleId",0x3cd);
  }
LAB_18007c9f1:
  iVar4 = _Mtx_unlock(&DAT_1802b21b0);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  return iVar3;
}



/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 VM_M_GetGlobalCameraList(int *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong *plVar8;
  
                    /* 0x1452e0  92  VM_M_GetGlobalCameraList */
  if (param_1 != (int *)0x0) {
    *param_1 = 0;
    uVar7 = FUN_18008fbd0();
    iVar6 = _Mtx_lock(uVar7);
    if (iVar6 != 0) {
      std::_Throw_C_error(iVar6);
    }
    plVar8 = (longlong *)FUN_18008fb60();
    puVar1 = (undefined8 *)*plVar8;
    puVar2 = (undefined8 *)*puVar1;
    while (puVar2 != puVar1) {
      param_1[(longlong)*param_1 + 1] = *(int *)((longlong)puVar2 + 0x1c);
      *param_1 = *param_1 + 1;
      if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
        puVar3 = (undefined8 *)puVar2[2];
        if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
          cVar5 = *(char *)((longlong)*puVar3 + 0x19);
          puVar2 = puVar3;
          puVar3 = (undefined8 *)*puVar3;
          while (cVar5 == '\0') {
            cVar5 = *(char *)((longlong)*puVar3 + 0x19);
            puVar2 = puVar3;
            puVar3 = (undefined8 *)*puVar3;
          }
        }
        else {
          cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar4 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
          while ((puVar2 = puVar4, cVar5 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
            cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
            puVar4 = (undefined8 *)puVar2[1];
            puVar3 = puVar2;
          }
        }
      }
    }
    cVar5 = FUN_18001dbc0(1);
    if (cVar5 != '\0') {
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
      FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Current global camera num is %d",
                    "VM_M_GetGlobalCameraList",0x99a,*param_1);
    }
    iVar6 = _Mtx_unlock(uVar7);
    if (iVar6 != 0) {
      std::_Throw_C_error(iVar6);
    }
    return 0;
  }
  return 0xe0000001;
}


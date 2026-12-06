
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800fbab0(longlong param_1,int param_2)

{
  int *piVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  DWORD DVar7;
  undefined1 *puVar8;
  undefined1 *puVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  int iVar12;
  undefined8 uVar13;
  undefined8 local_40;
  longlong *plStack_38;
  
  if (*(longlong *)(param_1 + 0x18) == 0) {
    FUN_1801e8660((longlong *)(param_1 + 0x18),0,0);
  }
  for (iVar12 = 0; puVar9 = (undefined1 *)0x0, iVar12 < param_2; iVar12 = iVar12 + 1) {
    puVar8 = operator_new(0x20);
    if (puVar8 != (undefined1 *)0x0) {
      *puVar8 = 0;
      *(undefined8 *)(puVar8 + 0x18) = 0;
      puVar9 = puVar8;
    }
    local_40 = 0;
    plStack_38 = (longlong *)0x0;
    FUN_1800fcbf0(&local_40,puVar9);
    uVar13 = local_40;
    cVar5 = FUN_18003f480(local_40);
    if (cVar5 == '\0') {
      cVar5 = FUN_18001dbc0(4);
      plVar11 = plStack_38;
      if (cVar5 != '\0') {
        DVar7 = GetLastError();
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
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Create thread failed, sys error code=%d",
                      "CConcurrentThreadPoolImpl::Spawn",0x5c,DVar7);
        plVar11 = plStack_38;
      }
    }
    else {
      iVar6 = _Mtx_lock(param_1 + 0x70);
      if (iVar6 != 0) {
        std::_Throw_C_error(iVar6);
      }
      puVar2 = *(undefined8 **)(param_1 + 0x60);
      if ((&local_40 < puVar2) && (puVar10 = *(undefined8 **)(param_1 + 0x58), puVar10 <= &local_40)
         ) {
        if (puVar2 == *(undefined8 **)(param_1 + 0x68)) {
          FUN_1800f1200(param_1 + 0x58);
        }
        puVar10 = (undefined8 *)
                  (((longlong)&local_40 - (longlong)puVar10 & 0xfffffffffffffff0U) +
                  *(longlong *)(param_1 + 0x58));
        puVar2 = *(undefined8 **)(param_1 + 0x60);
        plVar11 = plStack_38;
        if (puVar2 != (undefined8 *)0x0) {
          *puVar2 = 0;
          puVar2[1] = 0;
          lVar3 = puVar10[1];
          uVar13 = *puVar10;
          if (lVar3 != 0) {
            LOCK();
            piVar1 = (int *)(lVar3 + 8);
            *piVar1 = *piVar1 + 1;
            UNLOCK();
          }
          FUN_180015c40(puVar2,uVar13);
          plVar11 = plStack_38;
        }
      }
      else {
        if (puVar2 == *(undefined8 **)(param_1 + 0x68)) {
          FUN_1800f1200(param_1 + 0x58);
        }
        plVar11 = plStack_38;
        puVar2 = *(undefined8 **)(param_1 + 0x60);
        if (puVar2 != (undefined8 *)0x0) {
          *puVar2 = 0;
          puVar2[1] = 0;
          if (plStack_38 != (longlong *)0x0) {
            LOCK();
            *(int *)(plStack_38 + 1) = (int)plStack_38[1] + 1;
            UNLOCK();
            uVar13 = local_40;
          }
          FUN_180015c40(puVar2,uVar13,plStack_38);
        }
      }
      *(longlong *)(param_1 + 0x60) = *(longlong *)(param_1 + 0x60) + 0x10;
      iVar6 = _Mtx_unlock(param_1 + 0x70);
      if (iVar6 != 0) {
        std::_Throw_C_error(iVar6);
      }
    }
    plVar4 = plStack_38;
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar11 = plVar11 + 1;
      lVar3 = *plVar11;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)lVar3 == 1) {
        (**(code **)*plStack_38)(plStack_38);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        iVar6 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar6 == 1) {
          (**(code **)(*plStack_38 + 8))();
        }
      }
    }
  }
  if (*(char *)(param_1 + 0x48) != '\0') {
    FUN_1800fc570(param_1);
  }
  return 1;
}



/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800e3650(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  char cVar4;
  DWORD DVar5;
  longlong *plVar6;
  
  puVar1 = *(undefined8 **)(param_1 + 8);
  puVar2 = (undefined8 *)*puVar1;
  do {
    if (puVar2 == puVar1) {
      plVar3 = *(longlong **)(param_1 + 8);
      plVar6 = (longlong *)*plVar3;
      *plVar3 = (longlong)plVar3;
      *(longlong *)(*(longlong *)(param_1 + 8) + 8) = *(longlong *)(param_1 + 8);
      *(undefined8 *)(param_1 + 0x10) = 0;
      if (plVar6 != *(longlong **)(param_1 + 8)) {
        do {
          plVar3 = (longlong *)*plVar6;
          operator_delete(plVar6);
          plVar6 = plVar3;
        } while (plVar3 != (longlong *)*(longlong *)(param_1 + 8));
      }
      return;
    }
    DVar5 = WaitForSingleObject((HANDLE)puVar2[2],0xffffffff);
    if ((DVar5 & 0xffffff7f) == 0) {
LAB_1800e3757:
      if ((DAT_1802b4230 & 1) == 0) {
        DAT_1802b4230 = DAT_1802b4230 | 1;
        FUN_18007fb80();
        atexit(thunk_FUN_18007fd40);
      }
      FUN_180080ee0(&DAT_1802b4240);
    }
    else {
      if (DVar5 == 0x102) {
        DVar5 = 0x102;
      }
      else {
        DVar5 = GetLastError();
        if (DVar5 == 0) goto LAB_1800e3757;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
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
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] wait event fail, nRet = %x",
                      "CProcedureCommHandler::WaitDelayTask",0x76,DVar5);
      }
    }
    puVar2 = (undefined8 *)*puVar2;
  } while( true );
}


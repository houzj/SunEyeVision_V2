
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong VM_M_SubScribe(int *param_1)

{
  int iVar1;
  char cVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  int *piVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  undefined1 auStack_188 [32];
  undefined4 local_168;
  undefined8 *local_160;
  undefined1 local_158 [272];
  undefined1 local_48;
  undefined7 uStack_47;
  undefined8 local_38;
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13b860  234  VM_M_SubScribe */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_188;
  if (param_1 == (int *)0x0) {
    uVar4 = 0xe0000001;
  }
  else {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      local_160 = (undefined8 *)FUN_180106a70(&local_48,param_1);
      if (0xf < (ulonglong)local_160[3]) {
        local_160 = (undefined8 *)*local_160;
      }
      uVar5 = FUN_18001db50();
      local_168 = 0x30b;
      FUN_180015b40(uVar5,2,"[%s@%d] %s","VM_M_SubScribe");
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
    }
    uVar10 = 0;
    uVar4 = uVar10;
    if (0 < *param_1) {
      piVar7 = param_1 + 2;
      uVar8 = uVar10;
      uVar9 = uVar10;
      while ((longlong)uVar9 < 0x80) {
        iVar1 = piVar7[-1];
        local_30 = 0xf;
        local_38 = 0;
        local_48 = 0;
        uVar4 = uVar10;
        if ((char)*piVar7 != '\0') {
          uVar4 = 0xffffffffffffffff;
          do {
            uVar4 = uVar4 + 1;
          } while (*(char *)((longlong)piVar7 + uVar4) != '\0');
        }
        FUN_180006300(&local_48,piVar7,uVar4);
        FUN_180144360(piVar7 + 0x30,local_158);
        if ((DAT_1802b3cd8 & 1) == 0) {
          DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
          FUN_1800fb080();
          atexit(FUN_180202fd0);
        }
        uVar3 = FUN_1800fb140(&DAT_1802b3ce0,iVar1,&local_48,local_158);
        uVar4 = (ulonglong)uVar3;
        if (uVar3 != 0) {
          if (0xf < local_30) {
            operator_delete((void *)CONCAT71(uStack_47,local_48));
          }
          break;
        }
        if (0xf < local_30) {
          operator_delete((void *)CONCAT71(uStack_47,local_48));
        }
        uVar3 = (int)uVar8 + 1;
        uVar8 = (ulonglong)uVar3;
        uVar9 = uVar9 + 1;
        piVar7 = piVar7 + 0xb5;
        if (*param_1 <= (int)uVar3) break;
      }
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      puVar6 = (undefined8 *)FUN_18008f870(&local_48,uVar4);
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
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
      local_168 = 0x31e;
      local_160 = puVar6;
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] return code: %s","VM_M_SubScribe");
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
    }
  }
  return uVar4;
}


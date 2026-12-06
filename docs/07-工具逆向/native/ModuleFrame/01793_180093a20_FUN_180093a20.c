
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180093a20(undefined8 param_1)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *plVar12;
  undefined1 auStack_98 [32];
  undefined8 *local_78;
  undefined1 local_70;
  longlong *local_68;
  undefined8 local_60;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_60 = param_1;
  if ((DAT_1802b3ec0 & 1) == 0) {
    DAT_1802b3ec0 = DAT_1802b3ec0 | 1;
    FUN_18009b460();
    atexit((_func_5014 *)&LAB_1802031f0);
  }
  if (DAT_1802b3ee0 != 0) {
    local_68 = DAT_1802b3ed8;
    plVar12 = (longlong *)*DAT_1802b3ed8;
    plVar11 = DAT_1802b3ed8;
    if (plVar12 != DAT_1802b3ed8) {
      do {
        uVar8 = local_60;
        puVar2 = (undefined8 *)plVar12[5];
        puVar3 = (undefined8 *)*puVar2;
        while (puVar3 != puVar2) {
          lVar7 = plVar12[4];
          local_38 = 0xf;
          local_40 = 0;
          local_50 = 0;
          FUN_180006470(&local_50,puVar3 + 4,0,0xffffffffffffffff);
          puVar4 = *(undefined8 **)puVar3[9];
          puVar9 = local_78;
          for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
            local_78 = puVar5 + 2;
            if (*(int *)*local_78 != 3) {
              local_70 = 0;
              FUN_1800942b0(uVar8,(int)lVar7);
              puVar9 = local_78;
            }
            local_78 = puVar9;
            puVar9 = local_78;
          }
          local_78 = puVar9;
          if (0xf < local_38) {
            operator_delete((void *)CONCAT71(uStack_4f,local_50));
          }
          plVar11 = local_68;
          if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
            puVar4 = (undefined8 *)puVar3[2];
            if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
              cVar1 = *(char *)((longlong)*puVar4 + 0x19);
              puVar3 = puVar4;
              puVar4 = (undefined8 *)*puVar4;
              while (cVar1 == '\0') {
                cVar1 = *(char *)((longlong)*puVar4 + 0x19);
                puVar3 = puVar4;
                puVar4 = (undefined8 *)*puVar4;
              }
            }
            else {
              cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
              puVar5 = (undefined8 *)puVar3[1];
              puVar4 = puVar3;
              while ((puVar3 = puVar5, cVar1 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
                cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
                puVar5 = (undefined8 *)puVar3[1];
                puVar4 = puVar3;
              }
            }
          }
        }
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar6 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar6 + 0x19);
            plVar12 = plVar6;
            plVar6 = (longlong *)*plVar6;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar6 + 0x19);
              plVar12 = plVar6;
              plVar6 = (longlong *)*plVar6;
            }
          }
          else {
            cVar1 = *(char *)(plVar12[1] + 0x19);
            plVar10 = (longlong *)plVar12[1];
            plVar6 = plVar12;
            while ((plVar12 = plVar10, cVar1 == '\0' && (plVar6 == (longlong *)plVar12[2]))) {
              cVar1 = *(char *)(plVar12[1] + 0x19);
              plVar10 = (longlong *)plVar12[1];
              plVar6 = plVar12;
            }
          }
        }
      } while (plVar12 != plVar11);
    }
  }
  return;
}


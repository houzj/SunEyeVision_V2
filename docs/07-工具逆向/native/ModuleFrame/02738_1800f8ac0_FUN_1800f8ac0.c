
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800f8ac0(longlong param_1,undefined8 param_2)

{
  int iVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined8 *puVar4;
  int *piVar5;
  undefined8 *puVar6;
  char cVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  int iVar12;
  undefined1 auStack_78 [48];
  undefined8 local_48;
  undefined4 local_40;
  undefined8 local_38;
  ulonglong local_30;
  
  local_38 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_40 = 0;
  if (*(longlong *)(param_1 + 0x58) == 0) {
    uVar8 = 0xe0000001;
  }
  else {
    puVar2 = *(undefined8 **)(param_1 + 0x50);
    puVar11 = (undefined8 *)*puVar2;
    local_48 = param_2;
    while (puVar11 != puVar2) {
      puVar6 = puVar11 + 4;
      if (((undefined8 *)puVar11[8] != (undefined8 *)0x0) &&
         (cVar7 = (*(code *)**(undefined8 **)puVar11[8])(), cVar7 == '\0')) {
        lVar3 = *(longlong *)(puVar11[8] + 0x10);
        lVar9 = FUN_180007510(param_2);
        *(uint *)(lVar9 + 0x10) = *(uint *)(lVar9 + 0x10) | 1;
        puVar4 = *(undefined8 **)(lVar9 + 0x18);
        if (puVar4 == DAT_1802b15e8) {
          FUN_180001ac0(lVar9 + 0x18,puVar6);
        }
        else if (puVar4 != puVar6) {
          FUN_180006470(puVar4,puVar6,0,0xffffffffffffffff);
        }
        FUN_18003fca0(lVar9,"pointset");
        for (iVar12 = 0; param_2 = local_48, iVar12 < *(int *)(lVar3 + 0x30); iVar12 = iVar12 + 1) {
          uVar8 = *(undefined8 *)(*(longlong *)(lVar3 + 0x38) + 8 + (longlong)iVar12 * 8);
          piVar5 = *(int **)(lVar9 + 0x38);
          if (piVar5 == (int *)0x0) {
LAB_1800f8bd8:
            FUN_1801a3ee0(lVar9 + 0x28,*(int *)(lVar9 + 0x34) + 1);
LAB_1800f8be7:
            **(int **)(lVar9 + 0x38) = **(int **)(lVar9 + 0x38) + 1;
            uVar10 = FUN_18000ddc0(*(undefined8 *)(lVar9 + 0x28));
            *(undefined8 *)(*(longlong *)(lVar9 + 0x38) + 8 + (longlong)*(int *)(lVar9 + 0x30) * 8)
                 = uVar10;
            *(int *)(lVar9 + 0x30) = *(int *)(lVar9 + 0x30) + 1;
          }
          else {
            iVar1 = *(int *)(lVar9 + 0x30);
            if (*piVar5 <= iVar1) {
              if ((piVar5 == (int *)0x0) || (*piVar5 == *(int *)(lVar9 + 0x34))) goto LAB_1800f8bd8;
              goto LAB_1800f8be7;
            }
            uVar10 = *(undefined8 *)(piVar5 + (longlong)iVar1 * 2 + 2);
            *(int *)(lVar9 + 0x30) = iVar1 + 1;
          }
          FUN_180006470(uVar10,uVar8,0,0xffffffffffffffff);
        }
      }
      if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
        puVar6 = (undefined8 *)puVar11[2];
        if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
          cVar7 = *(char *)((longlong)*puVar6 + 0x19);
          puVar11 = puVar6;
          puVar6 = (undefined8 *)*puVar6;
          while (cVar7 == '\0') {
            cVar7 = *(char *)((longlong)*puVar6 + 0x19);
            puVar11 = puVar6;
            puVar6 = (undefined8 *)*puVar6;
          }
        }
        else {
          cVar7 = *(char *)((longlong)puVar11[1] + 0x19);
          puVar4 = (undefined8 *)puVar11[1];
          puVar6 = puVar11;
          while ((puVar11 = puVar4, cVar7 == '\0' && (puVar6 == (undefined8 *)puVar11[2]))) {
            cVar7 = *(char *)((longlong)puVar11[1] + 0x19);
            puVar4 = (undefined8 *)puVar11[1];
            puVar6 = puVar11;
          }
        }
      }
    }
    uVar8 = 0;
  }
  return uVar8;
}


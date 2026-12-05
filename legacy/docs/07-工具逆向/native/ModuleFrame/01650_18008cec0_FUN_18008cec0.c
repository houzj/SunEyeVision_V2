
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18008cec0(char *param_1,uint param_2,int *param_3)

{
  undefined8 *puVar1;
  uint uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 *puVar7;
  uint uVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  int iVar12;
  ulonglong uVar13;
  undefined1 auStack_198 [32];
  undefined8 *local_178;
  undefined8 uStack_170;
  undefined8 local_168;
  undefined8 local_160;
  uint local_158;
  undefined1 local_154 [268];
  ulonglong local_48;
  
  local_160 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  if (param_3 == (int *)0x0) {
    uVar4 = 0xe0000001;
  }
  else {
    uVar4 = 0;
    local_178 = (undefined8 *)0x0;
    uStack_170 = 0;
    local_168 = 0;
    uVar9 = uVar4;
    uVar11 = uVar4;
    uVar13 = uVar4;
    while ((int)uVar9 + 2U < param_2) {
      if (*param_1 != '\x04') {
        uVar4 = 0xe0000018;
        goto LAB_18008d065;
      }
      local_158 = 0;
      memset(local_154,0,0x100);
      uVar8 = (int)uVar9 + 6;
      if (param_2 <= uVar8) break;
      local_158 = *(uint *)(param_1 + 2);
      if (0x20 < local_158) break;
      uVar2 = local_158 * 8;
      uVar8 = uVar8 + uVar2;
      uVar9 = (ulonglong)uVar8;
      if (param_2 < uVar8) break;
      memcpy_s(local_154,0x100,param_1 + 6,(ulonglong)uVar2);
      param_1 = param_1 + 6 + uVar2;
      FUN_18008d290(&local_178);
      uVar11 = (ulonglong)((int)uVar11 + 1);
      if ((param_2 <= uVar8) || (uVar13 = uVar13 + 1, 7 < uVar13)) break;
    }
    iVar12 = (int)uVar11;
    if (iVar12 != 0) {
      puVar10 = local_178;
      do {
        lVar6 = 2;
        puVar5 = puVar10;
        puVar7 = (undefined8 *)((longlong)param_3 + (4 - (longlong)local_178) + (longlong)puVar10);
        do {
          uVar3 = puVar5[1];
          *puVar7 = *puVar5;
          puVar7[1] = uVar3;
          uVar3 = puVar5[3];
          puVar7[2] = puVar5[2];
          puVar7[3] = uVar3;
          uVar3 = puVar5[5];
          puVar7[4] = puVar5[4];
          puVar7[5] = uVar3;
          uVar3 = puVar5[7];
          puVar7[6] = puVar5[6];
          puVar7[7] = uVar3;
          uVar3 = puVar5[9];
          puVar7[8] = puVar5[8];
          puVar7[9] = uVar3;
          uVar3 = puVar5[0xb];
          puVar7[10] = puVar5[10];
          puVar7[0xb] = uVar3;
          uVar3 = puVar5[0xd];
          puVar7[0xc] = puVar5[0xc];
          puVar7[0xd] = uVar3;
          puVar1 = puVar7 + 0x10;
          uVar3 = puVar5[0xf];
          puVar7[0xe] = puVar5[0xe];
          puVar7[0xf] = uVar3;
          puVar5 = puVar5 + 0x10;
          lVar6 = lVar6 + -1;
          puVar7 = puVar1;
        } while (lVar6 != 0);
        *(undefined4 *)puVar1 = *(undefined4 *)puVar5;
        puVar10 = (undefined8 *)((longlong)puVar10 + 0x104);
        uVar11 = uVar11 - 1;
      } while (uVar11 != 0);
    }
    *param_3 = iVar12;
LAB_18008d065:
    if (local_178 != (undefined8 *)0x0) {
      operator_delete(local_178);
    }
  }
  return uVar4;
}



/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d8860(undefined8 *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  char cVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  char *pcVar8;
  char *pcVar9;
  longlong lVar10;
  char *pcVar11;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [4];
  undefined4 local_84;
  undefined8 local_80;
  void *local_78 [3];
  ulonglong local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_80 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (param_1[2] == 0) {
    local_88[0] = 0;
    uVar5 = FUN_1801af090(local_78,param_1);
    uVar6 = FUN_180193b80(local_58,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\tokenizer.cc",
                          0x414);
    uVar6 = FUN_180193d70(uVar6,
                          " Tokenizer::ParseStringAppend() passed text that could not have been tokenized as a string: "
                         );
    uVar5 = FUN_180193cb0(uVar6,uVar5);
    FUN_180193ca0(local_88,uVar5);
    FUN_180193c40(local_58);
    if (0xf < local_60) {
      operator_delete(local_78[0]);
    }
  }
  else {
    uVar2 = param_2[2];
    uVar1 = uVar2 + param_1[2];
    if (((((ulonglong)param_2[3] < uVar1) && (uVar2 <= uVar1)) && (param_2[3] != uVar1)) &&
       (cVar3 = FUN_1800065c0(param_2,uVar1,1), cVar3 != '\0')) {
      param_2[2] = uVar2;
      puVar7 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar7 = (undefined8 *)*param_2;
      }
      *(undefined1 *)((longlong)puVar7 + uVar2) = 0;
    }
    puVar7 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar7 = (undefined8 *)*param_1;
    }
    pcVar11 = (char *)((longlong)puVar7 + 1);
    cVar3 = *pcVar11;
    while (cVar3 != '\0') {
      if ((cVar3 == '\\') && (pcVar9 = pcVar11 + 1, *pcVar9 != '\0')) {
        cVar3 = *pcVar9;
        if ((byte)(cVar3 - 0x30U) < 8) {
          if ((byte)(cVar3 - 0x30U) < 10) {
            cVar3 = cVar3 + -0x30;
          }
          else if ((byte)(cVar3 + 0x9fU) < 0x1a) {
            cVar3 = cVar3 + -0x57;
          }
          else if ((byte)(cVar3 + 0xbfU) < 0x1a) {
            cVar3 = cVar3 + -0x37;
          }
          else {
            cVar3 = -1;
          }
          pcVar11 = pcVar11 + 2;
          if ((byte)(*pcVar11 - 0x30U) < 8) {
            cVar4 = *pcVar11;
            if ((byte)(cVar4 - 0x30U) < 10) {
              cVar4 = cVar4 + -0x30;
            }
            else if ((byte)(cVar4 + 0x9fU) < 0x1a) {
              cVar4 = cVar4 + -0x57;
            }
            else if ((byte)(cVar4 + 0xbfU) < 0x1a) {
              cVar4 = cVar4 + -0x37;
            }
            else {
              cVar4 = -1;
            }
            cVar3 = cVar4 + cVar3 * '\b';
            pcVar9 = pcVar11;
          }
          pcVar8 = pcVar9 + 1;
          pcVar11 = pcVar9;
          if ((byte)(*pcVar8 - 0x30U) < 8) {
            cVar4 = *pcVar8;
            if ((byte)(cVar4 - 0x30U) < 10) {
              cVar4 = cVar4 + -0x30;
            }
            else if ((byte)(cVar4 + 0x9fU) < 0x1a) {
              cVar4 = cVar4 + -0x57;
            }
            else if ((byte)(cVar4 + 0xbfU) < 0x1a) {
              cVar4 = cVar4 + -0x37;
            }
            else {
              cVar4 = -1;
            }
            cVar3 = cVar4 + cVar3 * '\b';
            pcVar11 = pcVar8;
          }
        }
        else {
          if (cVar3 != 'x') {
            pcVar11 = pcVar9;
            if ((cVar3 + 0xabU & 0xdf) == 0) {
              pcVar8 = (char *)FUN_1801d7e40(pcVar9,&local_84);
              if (pcVar8 == pcVar9) {
                FUN_180192570(param_2);
              }
              else {
                FUN_1801d71d0(local_84);
                pcVar11 = pcVar8 + -1;
              }
            }
            else {
              FUN_1801d8df0();
              FUN_180192570(param_2);
            }
            goto LAB_1801d8c02;
          }
          cVar3 = '\0';
          pcVar11 = pcVar11 + 2;
          cVar4 = *pcVar11;
          if ((((byte)(cVar4 - 0x30U) < 10) || ((byte)(cVar4 + 0x9fU) < 6)) ||
             ((byte)(cVar4 + 0xbfU) < 6)) {
            cVar3 = *pcVar11;
            pcVar9 = pcVar11;
            if ((byte)(cVar3 - 0x30U) < 10) {
              cVar3 = cVar3 + -0x30;
            }
            else if ((byte)(cVar3 + 0x9fU) < 0x1a) {
              cVar3 = cVar3 + -0x57;
            }
            else if ((byte)(cVar3 + 0xbfU) < 0x1a) {
              cVar3 = cVar3 + -0x37;
            }
            else {
              cVar3 = -1;
            }
          }
          pcVar8 = pcVar9 + 1;
          cVar4 = *pcVar8;
          if ((((byte)(cVar4 - 0x30U) < 10) || ((byte)(cVar4 + 0x9fU) < 6)) ||
             (pcVar11 = pcVar9, (byte)(cVar4 + 0xbfU) < 6)) {
            cVar4 = *pcVar8;
            if ((byte)(cVar4 - 0x30U) < 10) {
              cVar4 = cVar4 + -0x30;
            }
            else if ((byte)(cVar4 + 0x9fU) < 0x1a) {
              cVar4 = cVar4 + -0x57;
            }
            else if ((byte)(cVar4 + 0xbfU) < 0x1a) {
              cVar4 = cVar4 + -0x37;
            }
            else {
              cVar4 = -1;
            }
            cVar3 = cVar3 * '\x10' + cVar4;
            pcVar11 = pcVar8;
          }
        }
        puVar7 = param_2;
        if (0xf < (ulonglong)param_2[3]) {
          puVar7 = (undefined8 *)*param_2;
        }
        lVar10 = (longlong)puVar7 + param_2[2];
        puVar7 = param_2;
        if (0xf < (ulonglong)param_2[3]) {
          puVar7 = (undefined8 *)*param_2;
        }
        if (lVar10 != 0) {
          lVar10 = lVar10 - (longlong)puVar7;
        }
LAB_1801d8bf4:
        FUN_180191cf0(param_2,lVar10,1,cVar3);
      }
      else {
        pcVar9 = (char *)FUN_180176010(param_1,0);
        if ((cVar3 != *pcVar9) || (pcVar11[1] != '\0')) {
          puVar7 = param_2;
          if (0xf < (ulonglong)param_2[3]) {
            puVar7 = (undefined8 *)*param_2;
          }
          lVar10 = param_2[2] + (longlong)puVar7;
          puVar7 = param_2;
          if (0xf < (ulonglong)param_2[3]) {
            puVar7 = (undefined8 *)*param_2;
          }
          if (lVar10 != 0) {
            lVar10 = lVar10 - (longlong)puVar7;
          }
          goto LAB_1801d8bf4;
        }
      }
LAB_1801d8c02:
      pcVar11 = pcVar11 + 1;
      cVar3 = *pcVar11;
    }
  }
  return;
}


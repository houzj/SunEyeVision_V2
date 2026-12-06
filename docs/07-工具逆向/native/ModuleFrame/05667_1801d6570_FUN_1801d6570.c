
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_1801d6570(undefined8 *param_1,longlong param_2,longlong param_3)

{
  char *pcVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  uint uVar8;
  longlong lVar9;
  bool bVar10;
  undefined1 auStack_108 [32];
  longlong local_e8;
  undefined1 local_d8;
  undefined1 local_d7 [3];
  uint local_d4;
  undefined8 local_d0;
  undefined8 *local_c8;
  undefined1 local_c0 [56];
  undefined1 local_88 [55];
  char acStack_51 [17];
  ulonglong local_40;
  
  local_d0 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  lVar9 = 0;
  local_d4 = 0;
  local_c8 = param_1;
  iVar3 = sprintf(acStack_51 + 1,"%.1f");
  bVar10 = acStack_51[1] != '1';
  if (bVar10) {
    local_d7[0] = 0;
    uVar4 = FUN_180193b80(local_88,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\strtod.cc",0x3f
                         );
    local_d4 = 1;
    uVar4 = FUN_180193d70(uVar4,"CHECK failed: (temp[0]) == (\'1\'): ");
    FUN_180193ca0(local_d7,uVar4);
  }
  uVar8 = (uint)bVar10;
  if (bVar10) {
    uVar8 = 0;
    local_d4 = 0;
    FUN_180193c40(local_88);
  }
  if (acStack_51[iVar3] != '5') {
    local_d8 = 0;
    uVar4 = FUN_180193b80(local_c0,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\strtod.cc",0x40
                         );
    uVar8 = uVar8 | 2;
    local_d4 = uVar8;
    uVar4 = FUN_180193d70(uVar4,"CHECK failed: (temp[size-1]) == (\'5\'): ");
    FUN_180193ca0(&local_d8,uVar4);
  }
  if ((uVar8 & 2) != 0) {
    uVar8 = uVar8 & 0xfffffffd;
    local_d4 = uVar8;
    FUN_180193c40(local_c0);
  }
  if (6 < iVar3) {
    local_d8 = 0;
    uVar4 = FUN_180193b80(local_c0,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\strtod.cc",0x41
                         );
    uVar8 = uVar8 | 4;
    local_d4 = uVar8;
    uVar4 = FUN_180193d70(uVar4,"CHECK failed: (size) <= (6): ");
    FUN_180193ca0(&local_d8,uVar4);
  }
  if ((uVar8 & 4) != 0) {
    uVar8 = uVar8 & 0xfffffffb;
    local_d4 = uVar8;
    FUN_180193c40(local_c0);
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  local_d4 = uVar8 | 8;
  lVar5 = -1;
  do {
    lVar5 = lVar5 + 1;
  } while (*(char *)(param_2 + lVar5) != '\0');
  lVar5 = (longlong)iVar3 + -3 + lVar5;
  if ((param_1[3] != lVar5) && (cVar2 = FUN_1800065c0(param_1,lVar5,1), cVar2 != '\0')) {
    param_1[2] = 0;
    puVar6 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar6 = (undefined8 *)*param_1;
    }
    *(undefined1 *)puVar6 = 0;
  }
  puVar6 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar6 = (undefined8 *)*param_1;
  }
  puVar7 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar7 = (undefined8 *)*param_1;
  }
  local_e8 = param_3;
  FUN_1801d6930(param_1,param_1[2] + (longlong)puVar7,param_1[2] + (longlong)puVar6,param_2);
  FUN_18001f5e0(param_1,acStack_51 + 2,(longlong)(iVar3 + -2));
  pcVar1 = (char *)(param_3 + 1);
  if (*pcVar1 != '\0') {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (pcVar1[lVar9] != '\0');
  }
  FUN_18001f5e0(param_1,pcVar1,lVar9);
  return param_1;
}


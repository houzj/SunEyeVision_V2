// rea decompile_all
// name: FUN_180031260
// address: 0x180031260
// body: available
// range: 0x180031260-0x18003162a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180031322 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18003140b with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800314a6) */

undefined8 FUN_180031260(void *param_1,undefined8 *param_2,undefined2 *param_3)

{
  code *pcVar1;
  uint uVar2;
  int iVar3;
  undefined8 uVar4;
  char *pcVar5;
  byte *pbVar6;
  undefined1 *puVar7;
  undefined8 *puVar8;
  char *pcVar9;
  undefined1 *puVar10;
  ulonglong uVar11;
  ulonglong _Size;
  byte *pbVar13;
  longlong lVar14;
  rsize_t _MaxCount;
  undefined1 auStack_1f8 [32];
  undefined8 local_1d8;
  void *local_1d0 [3];
  ulonglong local_1b8;
  undefined1 local_1b0;
  undefined7 uStack_1af;
  ulonglong local_1a0;
  ulonglong local_198;
  char local_190;
  undefined7 uStack_18f;
  ulonglong local_180;
  ulonglong local_178;
  char local_170;
  undefined7 uStack_16f;
  undefined8 local_160;
  ulonglong local_158;
  char local_148 [256];
  ulonglong local_48;
  ulonglong uVar12;
  
  local_1d8 = 0xfffffffffffffffe;
  local_48 = DAT_18005c000 ^ (ulonglong)auStack_1f8;
  local_148[0] = '\0';
  memset(local_148 + 1,0,0xff);
  _MaxCount = 0xffffffffffffffff;
  do {
    _MaxCount = _MaxCount + 1;
  } while (*(char *)((longlong)param_1 + _MaxCount) != '\0');
  memcpy_s(local_148,0xff,param_1,_MaxCount);
  local_178 = 0xf;
  _Size = 0;
  local_180 = 0;
  local_190 = '\0';
  uVar12 = _Size;
  if (local_148[0] != '\0') {
    uVar11 = 0xffffffffffffffff;
    do {
      lVar14 = uVar11 + 1;
      uVar12 = uVar11 + 1;
      uVar11 = uVar11 + 1;
    } while (local_148[lVar14] != '\0');
  }
  if (uVar12 == 0xffffffffffffffff) {
    std::_Xlength_error("string too long");
    pcVar1 = (code *)swi(3);
    uVar4 = (*pcVar1)();
    return uVar4;
  }
  if (uVar12 < 0x10) {
    if (uVar12 == 0) {
      local_180 = 0;
      local_190 = '\0';
      goto LAB_18003134d;
    }
LAB_180031352:
    pcVar9 = (char *)CONCAT71(uStack_18f,local_190);
    pcVar5 = &local_190;
    if (0xf < local_178) {
      pcVar5 = pcVar9;
    }
    if (uVar12 != 0) {
      memcpy(pcVar5,local_148,uVar12);
      pcVar9 = (char *)CONCAT71(uStack_18f,local_190);
    }
    pcVar5 = &local_190;
    if (0xf < local_178) {
      pcVar5 = pcVar9;
    }
    local_180 = uVar12;
    pcVar5[uVar12] = '\0';
  }
  else {
    FUN_1800066a0(&local_190,uVar12,0);
LAB_18003134d:
    if (uVar12 != 0) goto LAB_180031352;
  }
  uVar12 = local_178;
  memset(local_148,0,0x100);
  pcVar9 = &local_190;
  if (0xf < uVar12) {
    pcVar9 = (char *)CONCAT71(uStack_18f,local_190);
  }
  sscanf(pcVar9,"tcp://%s");
  local_198 = 0xf;
  local_1a0 = 0;
  local_1b0 = 0;
  if (local_148[0] != '\0') {
    uVar12 = 0xffffffffffffffff;
    do {
      _Size = uVar12 + 1;
      lVar14 = uVar12 + 1;
      uVar12 = _Size;
    } while (local_148[lVar14] != '\0');
  }
  if (_Size == 0xffffffffffffffff) {
    std::_Xlength_error("string too long");
    pcVar1 = (code *)swi(3);
    uVar4 = (*pcVar1)();
    return uVar4;
  }
  if (_Size < 0x10) {
    if (_Size == 0) {
      local_1a0 = 0;
      local_1b0 = 0;
      goto LAB_18003143e;
    }
  }
  else {
    FUN_1800066a0(&local_1b0,_Size,0);
LAB_18003143e:
    if (_Size == 0) goto LAB_180031490;
  }
  puVar10 = (undefined1 *)CONCAT71(uStack_1af,local_1b0);
  puVar7 = &local_1b0;
  if (0xf < local_198) {
    puVar7 = puVar10;
  }
  if (_Size != 0) {
    memcpy(puVar7,local_148,_Size);
    puVar10 = (undefined1 *)CONCAT71(uStack_1af,local_1b0);
  }
  local_1a0 = _Size;
  puVar7 = &local_1b0;
  if (0xf < local_198) {
    puVar7 = puVar10;
  }
  puVar7[_Size] = 0;
LAB_180031490:
  uVar12 = local_198;
  puVar10 = (undefined1 *)CONCAT71(uStack_1af,local_1b0);
  if (local_1a0 == 0) {
LAB_1800315c8:
    uVar4 = 0;
LAB_1800315ca:
    if (0xf < uVar12) {
      operator_delete(puVar10);
    }
    local_198 = 0xf;
    local_1a0 = 0;
    local_1b0 = 0;
    if (0xf < local_178) {
      operator_delete((void *)CONCAT71(uStack_18f,local_190));
    }
    return uVar4;
  }
  puVar7 = &local_1b0;
  if (0xf < local_198) {
    puVar7 = puVar10;
  }
  pbVar13 = puVar7 + (local_1a0 - 1);
  do {
    if (*pbVar13 == 0x3a) {
      uVar2 = 0;
      if (*pbVar13 != 0x3a) {
        uVar2 = -(uint)(*pbVar13 < 0x3a) | 1;
      }
      if (uVar2 == 0) {
        puVar7 = &local_1b0;
        if (0xf < uVar12) {
          puVar7 = puVar10;
        }
        lVar14 = (longlong)pbVar13 - (longlong)puVar7;
        if (lVar14 != -1) {
          FUN_180031690(&local_1b0,&local_170,lVar14 + 1,0xffffffffffffffff);
          puVar8 = (undefined8 *)FUN_180031690(&local_1b0,local_1d0,0,lVar14);
          if (param_2 != puVar8) {
            if (0xf < (ulonglong)param_2[3]) {
              operator_delete((void *)*param_2);
            }
            param_2[3] = 0xf;
            param_2[2] = 0;
            *(undefined1 *)param_2 = 0;
            FUN_1800060f0(param_2,puVar8);
          }
          if (0xf < local_1b8) {
            operator_delete(local_1d0[0]);
          }
          pcVar9 = &local_170;
          if (0xf < local_158) {
            pcVar9 = (char *)CONCAT71(uStack_16f,local_170);
          }
          iVar3 = atoi(pcVar9);
          *param_3 = (short)iVar3;
          uVar4 = 1;
          if (0xf < local_158) {
            operator_delete((void *)CONCAT71(uStack_16f,local_170));
          }
          local_158 = 0xf;
          local_160 = 0;
          local_170 = '\0';
          puVar10 = (undefined1 *)CONCAT71(uStack_1af,local_1b0);
          uVar12 = local_198;
          goto LAB_1800315ca;
        }
        goto LAB_1800315c8;
      }
    }
    pbVar6 = (byte *)FUN_180006500(&local_1b0);
    if (pbVar13 == pbVar6) goto LAB_1800315c8;
    pbVar13 = pbVar13 + -1;
  } while( true );
}


// rea decompile_all
// name: FUN_180038d40
// address: 0x180038d40
// body: available
// range: 0x180038d40-0x180039003 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined * FUN_180038d40(byte *param_1,undefined8 param_2,int param_3)

{
  longlong lVar1;
  int iVar2;
  int iVar3;
  ulonglong uVar4;
  char *_Dest;
  ulonglong uVar5;
  int iVar6;
  uint *puVar7;
  ulonglong uVar8;
  uint uVar9;
  uint uVar10;
  ulonglong uVar11;
  size_t _Count;
  undefined1 auStack_128 [32];
  int local_108;
  uint uStack_104;
  int local_100;
  uint uStack_fc;
  int local_f8;
  byte *local_f0;
  uint local_e8 [8];
  char local_c8;
  undefined1 local_c7 [127];
  ulonglong local_48 [2];
  
  local_48[0] = DAT_18005c000 ^ (ulonglong)auStack_128;
  local_c8 = '\0';
  local_f8 = param_3;
  local_f0 = param_1;
  memset(local_c7,0,0x7f);
  uVar5 = 0;
  if ((param_1 == (byte *)0x0) || (param_3 == 0)) {
    return (undefined *)0x0;
  }
  local_e8[0] = 0;
  local_e8[1] = 0;
  local_e8[2] = 0;
  local_e8[3] = 0;
  local_e8[4] = 0;
  local_e8[5] = 0;
  local_e8[6] = 0;
  local_e8[7] = 0;
  uVar4 = uVar5;
  do {
    uVar8 = uVar4 / 2;
    uVar11 = uVar4 % 2;
    uVar9 = (int)uVar4 + 1;
    uVar4 = (ulonglong)uVar9;
    local_e8[(int)uVar8] = local_e8[(int)uVar8] | (uint)*param_1 << ((char)uVar11 * -8 + 8U & 0x1f);
    param_1 = param_1 + 1;
  } while ((int)uVar9 < 0x10);
  _Count = 0xffffffffffffffff;
  puVar7 = local_e8;
  iVar2 = -1;
  local_108 = -1;
  uStack_104 = 0;
  local_100 = -1;
  uStack_fc = 0;
  iVar6 = -1;
  uVar4 = uVar5;
  uVar8 = uVar5;
  uVar11 = uVar5;
  uVar9 = uStack_104;
  do {
    iVar3 = (int)uVar4;
    if (*puVar7 == 0) {
      if (iVar2 == -1) {
        uVar8 = 1;
        uStack_fc = 1;
        iVar2 = iVar3;
        local_100 = iVar3;
      }
      else {
        uStack_fc = (int)uVar8 + 1;
        uVar8 = (ulonglong)uStack_fc;
      }
    }
    else if (iVar2 != -1) {
      if ((iVar6 == -1) || ((int)uVar11 < (int)uVar8)) {
        local_108 = local_100;
        uStack_104 = uStack_fc;
        uVar11 = (ulonglong)uStack_fc;
        iVar6 = local_100;
        uVar9 = uStack_fc;
      }
      iVar2 = -1;
      local_100 = -1;
    }
    uVar4 = (ulonglong)(iVar3 + 1U);
    puVar7 = puVar7 + 1;
  } while ((int)(iVar3 + 1U) < 8);
  uVar10 = (uint)uVar11;
  if ((iVar2 != -1) && ((iVar6 == -1 || ((int)uVar9 < (int)uVar8)))) {
    local_108 = local_100;
    uStack_104 = uStack_fc;
    uVar10 = uStack_fc;
    iVar6 = local_100;
    uVar9 = uStack_fc;
  }
  if ((iVar6 != -1) && ((int)uVar9 < 2)) {
    iVar6 = -1;
  }
  uVar9 = local_e8[5];
  _Dest = &local_c8;
  uVar4 = uVar5;
  do {
    iVar2 = (int)uVar4;
    if (((iVar6 == -1) || (iVar2 < iVar6)) || ((int)(uVar10 + iVar6) <= iVar2)) {
      if (uVar5 != 0) {
        *_Dest = ':';
        _Dest = _Dest + 1;
      }
      if (((uVar5 == 6) && (iVar6 == 0)) && ((uVar10 == 6 || ((uVar10 == 5 && (uVar9 == 0xffff))))))
      {
        lVar1 = FUN_180038c80(local_f0 + 0xc,_Dest,(int)local_48 - (int)_Dest);
        if (lVar1 == 0) {
          return (undefined *)0x0;
        }
        do {
          _Count = _Count + 1;
        } while (_Dest[_Count] != '\0');
        goto LAB_180038fb0;
      }
      sprintf(_Dest,"%x");
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (_Dest[lVar1] != '\0');
      _Dest = _Dest + lVar1;
    }
    else if (iVar2 == iVar6) {
      *_Dest = ':';
      _Dest = _Dest + 1;
    }
    uVar5 = uVar5 + 1;
    uVar4 = (ulonglong)(iVar2 + 1);
    if (7 < (longlong)uVar5) {
      if ((iVar6 != -1) && (uVar10 + iVar6 == 8)) {
        *_Dest = ':';
        _Dest = _Dest + 1;
      }
      *_Dest = '\0';
      _Count = (size_t)local_f8;
      if (local_f8 < ((int)_Dest - (int)&local_c8) + 1) {
        return (undefined *)0x0;
      }
      _Dest = &local_c8;
LAB_180038fb0:
      strncpy(&DAT_180874040,_Dest,_Count);
      return &DAT_180874040;
    }
  } while( true );
}


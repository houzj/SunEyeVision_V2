// rea decompile_all
// name: FUN_18002c080
// address: 0x18002c080
// body: available
// range: 0x18002c080-0x18002c373 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

SOCKET FUN_18002c080(undefined8 param_1,undefined2 param_2)

{
  char cVar1;
  int iVar2;
  SOCKET s;
  undefined8 uVar3;
  char *pcVar4;
  undefined1 auStackY_78 [32];
  char local_38 [8];
  undefined1 local_30 [18];
  undefined8 local_1e;
  undefined2 local_16;
  ulonglong local_10;
  
  local_10 = DAT_18005c000 ^ (ulonglong)auStackY_78;
  s = socket(2,1,6);
  if (s == 0xffffffffffffffff) {
    cVar1 = FUN_180002bf0(4);
    if (cVar1 == '\0') {
      return 0xffffffffffffffff;
    }
    GetLastError();
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,4,"[%s@%d] Listen fail, HPR_CreateSocket fail, errCode<%d>","Listen");
    return 0xffffffffffffffff;
  }
  iVar2 = FUN_1800382f0(s);
  if (iVar2 == 0) {
    local_30._0_2_ = 0;
    local_30[2] = '\0';
    local_30[3] = '\0';
    local_30[4] = '\0';
    local_30[5] = '\0';
    local_30[6] = '\0';
    local_30[7] = '\0';
    local_30[8] = '\0';
    local_30[9] = '\0';
    local_30._10_8_ = 0;
    local_1e = 0;
    local_16 = 0;
    iVar2 = FUN_180039010(param_1,param_2,local_30);
    if (iVar2 != 0) {
      cVar1 = FUN_180002bf0(4);
      if (cVar1 != '\0') {
        GetLastError();
        uVar3 = FUN_180002910();
        FUN_180002af0(uVar3,4,
                      "[%s@%d] Listen fail, HPR_MakeAddrByString fail, Addr<%s:%d>, errCode<%d>",
                      "Listen");
        closesocket(s);
        return 0xffffffffffffffff;
      }
      goto LAB_18002c2f4;
    }
    local_38[0] = '\x01';
    local_38[1] = '\0';
    local_38[2] = '\0';
    local_38[3] = '\0';
    iVar2 = setsockopt(s,0xffff,4,local_38,4);
    if (iVar2 == 0) {
      iVar2 = 0x10;
      if (local_30._0_2_ != 2) {
        iVar2 = 0x1c;
      }
      iVar2 = bind(s,(sockaddr *)local_30,iVar2);
      if (iVar2 == 0) {
        iVar2 = listen(s,100);
        if (iVar2 == 0) {
          FUN_180038390(s);
          cVar1 = FUN_180002bf0(2);
          if (cVar1 != '\0') {
            uVar3 = FUN_180002910();
            FUN_180002af0(uVar3,2,"[%s@%d] Start Listen Port %d---socketfd[%d]-[%p]","Listen");
            return s;
          }
          return s;
        }
        cVar1 = FUN_180002bf0(4);
        if (cVar1 == '\0') goto LAB_18002c2f4;
        GetLastError();
        uVar3 = FUN_180002910();
        pcVar4 = "[%s@%d] Listen fail, HPR_Listen fail, errCode<%d>";
      }
      else {
        cVar1 = FUN_180002bf0(4);
        if (cVar1 == '\0') goto LAB_18002c2f4;
        GetLastError();
        uVar3 = FUN_180002910();
        pcVar4 = "[%s@%d] Listen fail, HPR_Bind fail, errCode<%d>";
      }
    }
    else {
      cVar1 = FUN_180002bf0(4);
      if (cVar1 == '\0') goto LAB_18002c2f4;
      GetLastError();
      uVar3 = FUN_180002910();
      pcVar4 = "[%s@%d] Listen fail, HPR_SetReuseAddr fail, errCode<%d>";
    }
  }
  else {
    cVar1 = FUN_180002bf0(4);
    if (cVar1 == '\0') goto LAB_18002c2f4;
    GetLastError();
    uVar3 = FUN_180002910();
    pcVar4 = "[%s@%d] Listen fail, HPR_SetBuffSize fail, errCode<%d>";
  }
  FUN_180002af0(uVar3,4,pcVar4,"Listen");
LAB_18002c2f4:
  closesocket(s);
  return 0xffffffffffffffff;
}

